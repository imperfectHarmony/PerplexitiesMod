using Microsoft.Xna.Framework;
using OddModName.Content.Items.Weapons.Melee;
using Terraria;
using Terraria.Audio;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Content.Projectiles
{
    public class BurnishedRapierLungeProjectile : ModProjectile
    {
        public override string Texture => "OddModName/Content/Items/Weapons/Melee/BurnishedRapier";
        public float CollisionWidth => 50f * Projectile.scale;
        public int Timer
        {
            get => (int)Projectile.ai[0];
            set => Projectile.ai[0] = value;
        }
        public bool IsLaunched
        {
            get => Projectile.ai[1] == 1f;
            set => Projectile.ai[1] = value ? 1f : 0f;
        }

        public float CurrentLungeSpeed
        {
            get => Projectile.ai[2];
            set => Projectile.ai[2] = value;
        }

        public bool HasRebounded
        {
            get => Projectile.localAI[0] == 1f;
            set => Projectile.localAI[0] = value ? 1f : 0f;
        }

        public const int MaxCharge = 15;
        public const float MinLungeSpeed = 8f;
        public const float MaxLungeSpeed = 12f;
        public const float ReboundSpeed = 7f;
        public const int LungeGraceFrames = 0;
        private int BaseDamage;
        public const int LungeCooldown = 45;
        public const int LungeDuration = 15;

        public override void SetDefaults()
        {
            Projectile.Size = new Vector2(42, 44);
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.scale = 1.2f;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.ownerHitCheck = true;
            Projectile.extraUpdates = 0;
            Projectile.timeLeft = 360;
            Projectile.hide = true;
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];

            if (!player.active || player.dead)
            {
                Projectile.Kill();
                return;
            }

            player.heldProj = Projectile.whoAmI;

            if (!IsLaunched)
            {
                ChargingAI(player);
            }
            else
            {
                LungeAI(player);
            }
        }

        private void ChargingAI(Player player)
        {
            Timer++;

            if (Timer == 1)
                BaseDamage = Projectile.damage;

            if (Timer == MaxCharge - 1)
                SoundEngine.PlaySound(SoundID.MaxMana);

            Vector2 direction = Projectile.velocity.SafeNormalize(Vector2.UnitX);

            if (Main.myPlayer == Projectile.owner)
            {
                Vector2 newDirection = Main.MouseWorld - player.Center;

                if (newDirection != Vector2.Zero)
                    newDirection.Normalize();
                else
                    newDirection = Vector2.UnitX * player.direction;

                if (Vector2.DistanceSquared(newDirection, Projectile.velocity) > 0.001f)
                {
                    Projectile.velocity = newDirection;
                    Projectile.netUpdate = true;
                }

                direction = newDirection;
            }

            direction = Projectile.velocity.SafeNormalize(Vector2.UnitX);

            if (direction.X != 0f)
                player.direction = direction.X > 0f ? 1 : -1;

            player.SetCompositeArmFront(
                true,
                Player.CompositeArmStretchAmount.Full,
                direction.ToRotation() + MathHelper.PiOver2
            );

            Vector2 playerCenter = player.RotatedRelativePoint(
                player.MountedCenter,
                reverseRotation: false,
                addGfxOffY: false
            );

            float chargePercent = Timer / (float)MaxCharge;

            float chargeOffset = MathHelper.Lerp(0f, 4f, chargePercent);

            Projectile.Center = playerCenter - direction * chargeOffset;

            Projectile.spriteDirection = direction.X >= 0f ? 1 : -1;

            Projectile.rotation =
                direction.ToRotation()
                + MathHelper.PiOver2
                - MathHelper.PiOver4 * Projectile.spriteDirection;

            SetVisualOffsets();

            if (Main.myPlayer == Projectile.owner && !player.channel)
            {
                Launch(player);
                return;
            }

            if (Timer >= MaxCharge)
                Timer = MaxCharge;

            if (Main.rand.NextBool(4))
            {
                Vector2 dustPosition =
                    Projectile.Center
                    + Main.rand.NextVector2Circular(
                        6f + chargePercent * 8f,
                        6f + chargePercent * 8f
                    );

                Dust dust = Dust.NewDustPerfect(
                    dustPosition,
                    DustID.InfernoFork,
                    -Projectile.velocity * (1f + chargePercent),
                    100,
                    default,
                    0.8f + chargePercent * 0.6f
                );

                dust.noGravity = true;
            }
        }

        private void Launch(Player player)
        {
            if (Main.myPlayer != Projectile.owner)
                return;

            SoundEngine.PlaySound(SoundID.Item71);

            float chargePercent = MathHelper.Clamp(Timer / (float)MaxCharge, 0f, 1f);

            IsLaunched = true;

            CurrentLungeSpeed = MathHelper.Lerp(MinLungeSpeed, MaxLungeSpeed, chargePercent);

            Projectile.damage = (int)MathHelper.Lerp(BaseDamage, BaseDamage * 3f, chargePercent);

            Projectile.velocity = Projectile.velocity.SafeNormalize(Vector2.UnitX);

            player.velocity = Projectile.velocity * CurrentLungeSpeed;

            Timer = 0;

            Projectile.netUpdate = true;

            player.armorEffectDrawShadow = true;
        }

        private void LungeAI(Player player)
        {
            Timer++;

            Vector2 direction = Projectile.velocity.SafeNormalize(Vector2.UnitX);

            if (Main.myPlayer == Projectile.owner)
            {
                player.velocity = direction * CurrentLungeSpeed;
            }

            if (direction.X != 0f)
            {
                player.direction = direction.X > 0f ? 1 : -1;
            }

            Vector2 playerCenter = player.RotatedRelativePoint(
                player.MountedCenter,
                reverseRotation: false,
                addGfxOffY: false
            );

            Projectile.Center = playerCenter + direction * 35f;

            Projectile.spriteDirection = direction.X >= 0f ? 1 : -1;

            Projectile.rotation =
                direction.ToRotation()
                + MathHelper.PiOver2
                - MathHelper.PiOver4 * Projectile.spriteDirection;

            SetVisualOffsets();

            if (Timer >= LungeDuration)
            {
                if (Main.myPlayer == Projectile.owner)
                {
                    player.GetModPlayer<BurnishedRapierPlayer>().RapierLungeCooldown =
                        LungeCooldown;
                }

                Projectile.Kill();
            }
        }

        private void SetVisualOffsets()
        {
            const int HalfSpriteWidth = 42 / 2;

            int HalfProjWidth = Projectile.width / 2;
            int HalfProjHeight = Projectile.height / 2;

            // Vanilla configuration for "hitbox in middle of sprite"
            //DrawOriginOffsetX = 0;
            //DrawOffsetX = -(HalfSpriteWidth - HalfProjWidth);
            //DrawOriginOffsetY = -(HalfSpriteHeight - HalfProjHeight);

            // Vanilla configuration for "hitbox towards the end"
            if (Projectile.spriteDirection == 1)
            {
                DrawOriginOffsetX = -(HalfProjWidth - HalfSpriteWidth);
                DrawOffsetX = (int)-DrawOriginOffsetX * 2;
                DrawOriginOffsetY = 0;
            }
            else
            {
                DrawOriginOffsetX = (HalfProjWidth - HalfSpriteWidth);
                DrawOffsetX = 0;
                DrawOriginOffsetY = 0;
            }
        }

        public override bool ShouldUpdatePosition()
        {
            return false;
        }

        public override void CutTiles()
        {
            DelegateMethods.tilecut_0 = TileCuttingContext.AttackProjectile;
            Vector2 start = Projectile.Center;
            Vector2 end = start + Projectile.velocity.SafeNormalize(-Vector2.UnitY) * 10f;
            Utils.PlotTileLine(start, end, CollisionWidth, DelegateMethods.CutTiles);
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Vector2 direction = Projectile.velocity.SafeNormalize(Vector2.UnitX);

            Vector2 start = Projectile.Center;
            Vector2 end = Projectile.Center + direction * 40f;

            float collisionPoint = 0f;

            return Collision.CheckAABBvLineCollision(
                targetHitbox.TopLeft(),
                targetHitbox.Size(),
                start,
                end,
                CollisionWidth,
                ref collisionPoint
            );
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (HasRebounded)
                return;

            HasRebounded = true;

            Player player = Main.player[Projectile.owner];

            Vector2 direction = Projectile.velocity.SafeNormalize(Vector2.UnitX);

            if (Main.myPlayer == Projectile.owner)
            {
                player.velocity = -direction * ReboundSpeed;

                BurnishedRapierPlayer modPlayer = player.GetModPlayer<BurnishedRapierPlayer>();

                modPlayer.RapierLungeCooldown = 0;
                modPlayer.RapierReboundReady = true;
            }

            target.AddBuff(BuffID.OnFire3, 300);

            for (int i = 0; i < 25; i++)
            {
                Vector2 dustVelocity = Main.rand.NextVector2Circular(5f, 5f);

                Dust dust = Dust.NewDustPerfect(
                    target.Center,
                    DustID.InfernoFork,
                    dustVelocity,
                    100,
                    default,
                    Main.rand.NextFloat(1f, 1.6f)
                );

                dust.noGravity = true;
            }

            Projectile.Kill();
        }

        public override void OnKill(int timeLeft)
        {
            Player player = Main.player[Projectile.owner];

            if (player.active)
            {
                player.GetModPlayer<BurnishedRapierPlayer>().RapierCharging = false;
            }
        }

        public override bool? CanHitNPC(NPC target)
        {
            if (Projectile.owner != Main.myPlayer)
                return false;

            if (!IsLaunched || HasRebounded)
                return false;

            if (target.townNPC || target.friendly || target.dontTakeDamage)
                return false;

            return Timer > LungeGraceFrames;
        }
    }
}
