using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Content.Projectiles
{
    public class BurnishedRapierProjectile : ModProjectile
    {
        public override string Texture => "OddModName/Content/Items/Weapons/Melee/BurnishedRapier";

        public const int FadeInDuration = 7;
        public const int FadeOutDuration = 4;
        public const int TotalDuration = 12;
        public float CollisionWidth => 16f * Projectile.scale;
        public int Timer
        {
            get => (int)Projectile.ai[0];
            set => Projectile.ai[0] = value;
        }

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
            Projectile.extraUpdates = 1;
            Projectile.timeLeft = 360;
            Projectile.hide = true;
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];

            Timer += 1;
            if (Timer >= TotalDuration)
            {
                Projectile.Kill();
                return;
            }
            else
            {
                player.heldProj = Projectile.whoAmI;
            }

            // Fade in and out
            Projectile.Opacity =
                Utils.GetLerpValue(0f, FadeInDuration, Timer, clamped: true)
                * Utils.GetLerpValue(
                    TotalDuration,
                    TotalDuration - FadeOutDuration,
                    Timer,
                    clamped: true
                );

            Vector2 playerCenter = player.RotatedRelativePoint(
                player.MountedCenter,
                reverseRotation: false,
                addGfxOffY: false
            );
            Projectile.Center = playerCenter + Projectile.velocity * (Timer - 1f);

            Projectile.spriteDirection = (
                Vector2.Dot(Projectile.velocity, Vector2.UnitX) >= 0f
            ).ToDirectionInt();

            Projectile.rotation =
                Projectile.velocity.ToRotation()
                + MathHelper.PiOver2
                - MathHelper.PiOver4 * Projectile.spriteDirection;

            SetVisualOffsets();

            if (Main.rand.NextBool(2))
            {
                Vector2 direction = Projectile.velocity.SafeNormalize(Vector2.UnitX);

                float offset = Main.rand.NextFloat(-10f, 15f);

                Vector2 dustPosition = Projectile.Center + direction * offset;

                Dust dust = Dust.NewDustPerfect(
                    dustPosition,
                    DustID.InfernoFork,
                    -direction * Main.rand.NextFloat(0.5f, 1.5f),
                    100,
                    default,
                    Main.rand.NextFloat(0.5f, 0.9f)
                );

                dust.noGravity = true;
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
            Vector2 start = Projectile.Center;
            Vector2 end = start + Projectile.velocity * 20f;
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
            target.AddBuff(BuffID.OnFire3, 300);

            for (int i = 0; i < 6; i++)
            {
                Vector2 velocity = Main.rand.NextVector2Circular(2f, 2f);

                Dust dust = Dust.NewDustPerfect(
                    target.Center,
                    DustID.InfernoFork,
                    velocity,
                    100,
                    default,
                    Main.rand.NextFloat(0.7f, 1.1f)
                );

                dust.noGravity = true;
            }
        }
    }
}
