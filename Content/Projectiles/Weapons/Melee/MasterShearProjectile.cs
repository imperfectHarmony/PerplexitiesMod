using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OddModName.Content.Buffs;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Content.Projectiles.Weapons
{
    public class MasterShearProjectile : ModProjectile
    {
        public override string Texture =>
            "OddModName/Content/Projectiles/Weapons/Melee/HunterShearProjectile";

        private const float SWINGRANGE = 1.67f * (float)Math.PI; // The angle a swing attack covers (300 deg)
        private const float FIRSTHALFSWING = 0.45f; // How much of the swing happens before it reaches the target angle (in relation to swingRange)
        private const float SPINRANGE = 3.5f * (float)Math.PI; // The angle a spin attack covers (630 degrees)
        private const float WINDUP = 0.15f; // How far back the player's hand goes when winding their attack (in relation to swingRange)
        private const float UNWIND = 0.4f; // When should the sword start disappearing
        private const float SPINTIME = 2.5f; // How much longer a spin is than a swing
        private const float SNIPOPENANGLE = (float)Math.PI / 3f;
        private const float SNIPOVERSHOOT = (float)Math.PI / 24f;

        private const float SNIPTIME = 1.2f;

        public const float BLADE_LENGTH = 70f;
        public const float BLADE_WIDTH = 15f;

        private enum AttackType // Which attack is being performed
        {
            // Swings are normal sword swings that can be slightly aimed
            // Swings goes through the full cycle of animations
            Swing,

            // Spins are swings that go full circle
            // They are slower and deal more knockback
            Spin,

            // Snips are swings that articulate both blades to cut in the middle
            // They always crit and have increased armour penetration
            Snip,
        }

        private enum AttackStage // What stage of the attack is being executed, see functions found in AI for description
        {
            Prepare,
            Execute,
            Unwind,
        }

        // These properties wrap the usual ai and localAI arrays for cleaner and easier to understand code.
        private AttackType CurrentAttack
        {
            get => (AttackType)Projectile.ai[0];
            set => Projectile.ai[0] = (float)value;
        }

        private AttackStage CurrentStage
        {
            get => (AttackStage)Projectile.localAI[0];
            set
            {
                Projectile.localAI[0] = (float)value;
                Timer = 0; // reset the timer when the projectile switches states
            }
        }

        // Variables to keep track of during runtime
        public ref float InitialAngle => ref Projectile.ai[1]; // Angle aimed in (with constraints)

        private ref float Timer => ref Projectile.ai[2]; // Timer to keep track of progression of each stage
        public ref float Progress => ref Projectile.localAI[1]; // Position of sword relative to initial angle
        private ref float Size => ref Projectile.localAI[2]; // Size of sword

        // We define timing functions for each stage, taking into account melee attack speed
        // Note that you can change this to suit the need of your projectile
        private float prepTime => 18f / Owner.GetTotalAttackSpeed(Projectile.DamageType);

        private float execTime => 12f / Owner.GetTotalAttackSpeed(Projectile.DamageType);
        private float hideTime => 24f / Owner.GetTotalAttackSpeed(Projectile.DamageType);
        private Player Owner => Main.player[Projectile.owner];

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.HeldProjDoesNotUsePlayerGfxOffY[Type] = true;
            ProjectileID.Sets.AllowsContactDamageFromJellyfish[Type] = false;
        }

        public bool IsSnipping => CurrentAttack == AttackType.Snip;
        public bool IsPrepping => CurrentStage == AttackStage.Prepare;
        public bool IsSpinning => CurrentAttack == AttackType.Spin;

        public override void SetDefaults()
        {
            Projectile.width = 76; // Hitbox width of projectile
            Projectile.height = 70; // Hitbox height of projectile
            Projectile.friendly = true; // Projectile hits enemies
            Projectile.timeLeft = 10000; // Time it takes for projectile to expire
            Projectile.penetrate = -1; // Projectile pierces infinitely
            Projectile.tileCollide = false; // Projectile does not collide with tiles
            Projectile.usesLocalNPCImmunity = true; // Uses local immunity frames
            Projectile.localNPCHitCooldown = -1; // We set this to -1 to make sure the projectile doesn't hit twice
            Projectile.ownerHitCheck = true; // Make sure the owner of the projectile has line of sight to the target (aka can't hit things through tile).
            Projectile.DamageType = DamageClass.Melee; // Projectile is a melee projectile
        }

        public override void OnSpawn(IEntitySource source)
        {
            Projectile.spriteDirection = Main.MouseWorld.X > Owner.MountedCenter.X ? 1 : -1;
            float targetAngle = (Main.MouseWorld - Owner.MountedCenter).ToRotation();

            if (CurrentAttack == AttackType.Spin)
            {
                InitialAngle = (float)(-Math.PI / 2 - Math.PI * 1 / 3 * Projectile.spriteDirection); // For the spin, starting angle is designated based on direction of hit
            }
            else
            {
                if (CurrentAttack != AttackType.Snip)
                {
                    if (Projectile.spriteDirection == 1)
                    {
                        targetAngle = MathHelper.Clamp(
                            targetAngle,
                            (float)-Math.PI * 1 / 3,
                            (float)Math.PI * 1 / 6
                        );
                    }
                    else
                    {
                        if (targetAngle < 0)
                        {
                            targetAngle += 2f * (float)Math.PI;
                        }

                        targetAngle = MathHelper.Clamp(
                            targetAngle,
                            (float)Math.PI * 5 / 6,
                            (float)Math.PI * 4 / 3
                        );
                    }
                }

                if (CurrentAttack == AttackType.Swing)
                {
                    InitialAngle =
                        targetAngle - FIRSTHALFSWING * SWINGRANGE * Projectile.spriteDirection; // Otherwise, we calculate the angle
                }
                else
                {
                    InitialAngle = targetAngle;
                }
            }
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            // Projectile.spriteDirection for this projectile is derived from the mouse position of the owner in OnSpawn, as such it needs to be synced. spriteDirection is not one of the fields automatically synced over the network. All Projectile.ai slots are used already, so we will sync it manually.
            writer.Write((sbyte)Projectile.spriteDirection);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            Projectile.spriteDirection = reader.ReadSByte();
        }

        public override void AI()
        {
            if (Main.myPlayer == Projectile.owner)
            {
                bool childExists = false;

                for (int i = 0; i < Main.maxProjectiles; i++)
                {
                    Projectile p = Main.projectile[i];

                    if (
                        p.active
                        && p.type == ModContent.ProjectileType<ChildShearProjectile>()
                        && p.owner == Projectile.owner
                        && (int)p.ai[0] == Projectile.whoAmI
                    )
                    {
                        childExists = true;
                        break;
                    }
                }

                if (!childExists)
                {
                    Projectile.NewProjectile(
                        Projectile.GetSource_FromThis(),
                        Projectile.Center,
                        Vector2.Zero,
                        ModContent.ProjectileType<ChildShearProjectile>(),
                        Projectile.damage,
                        Projectile.knockBack,
                        Projectile.owner,
                        Projectile.whoAmI
                    );
                }
            }

            // Extend use animation until projectile is killed
            Owner.itemAnimation = 2;
            Owner.itemTime = 2;

            // Kill the projectile if the player dies or gets crowd controlled
            if (!Owner.active || Owner.dead || Owner.noItems || Owner.CCed)
            {
                Projectile.Kill();
                return;
            }

            // AI depends on stage and attack
            // Note that these stages are to facilitate the scaling effect at the beginning and end
            // If this is not desirable for you, feel free to simplify
            switch (CurrentStage)
            {
                case AttackStage.Prepare:
                    PrepareStrike();
                    break;

                case AttackStage.Execute:
                    ExecuteStrike();
                    break;

                default:
                    UnwindStrike();
                    break;
            }

            SetSwordPosition();
            SpawnEnergyDust();
            Timer++;
        }

        public void SpawnBladeDust(float rotation)
        {
            Vector2 direction = rotation.ToRotationVector2();

            float bladeDistance = BLADE_LENGTH * Projectile.scale;

            if (Main.rand.NextBool(3))
            {
                float distance = Main.rand.NextFloat(bladeDistance * 0.35f, bladeDistance);

                Vector2 position = Owner.MountedCenter + direction * distance;

                Vector2 tangent = direction.RotatedBy(MathHelper.PiOver2);

                Vector2 velocity =
                    tangent * Main.rand.NextFloat(-1.5f, 1.5f)
                    + direction * Main.rand.NextFloat(0.2f, 1.2f);

                Dust dust = Dust.NewDustPerfect(
                    position,
                    DustID.BlueCrystalShard,
                    velocity,
                    80,
                    Color.Cyan,
                    Main.rand.NextFloat(0.55f, 0.9f)
                );

                dust.noGravity = true;
            }

            if (Main.rand.NextBool(10))
            {
                Vector2 position =
                    Owner.MountedCenter
                    + direction * Main.rand.NextFloat(bladeDistance * 0.75f, bladeDistance);

                Dust dust = Dust.NewDustPerfect(
                    position,
                    DustID.GemSapphire,
                    direction * Main.rand.NextFloat(1f, 2.5f),
                    60,
                    Color.White,
                    Main.rand.NextFloat(0.8f, 1.2f)
                );

                dust.noGravity = true;
            }
        }

        private void SpawnEnergyDust()
        {
            SpawnBladeDust(Projectile.rotation);

            Lighting.AddLight(Projectile.Center, 0.03f, 0.15f, 0.22f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;

            Vector2 origin = new Vector2(Projectile.width / 2f, Projectile.height / 2f);

            float rotation = Projectile.rotation + MathHelper.PiOver4;

            SpriteEffects effects = SpriteEffects.None;

            if (Projectile.spriteDirection == -1)
            {
                rotation += MathHelper.PiOver2;
                effects = SpriteEffects.FlipHorizontally;
            }

            Main.spriteBatch.Draw(
                texture,
                Projectile.Center - Main.screenPosition,
                null,
                lightColor * Projectile.Opacity,
                rotation,
                origin,
                Projectile.scale,
                effects,
                0f
            );

            return false;
        }

        // Find the start and end of the sword and use a line collider to check for collision with enemies
        public bool CheckBladeCollision(Rectangle targetHitbox, float rotation)
        {
            Vector2 start = Owner.MountedCenter;

            Vector2 end = start + rotation.ToRotationVector2() * (BLADE_LENGTH * Projectile.scale);

            float collisionPoint = 0f;

            return Collision.CheckAABBvLineCollision(
                targetHitbox.TopLeft(),
                targetHitbox.Size(),
                start,
                end,
                BLADE_WIDTH * Projectile.scale,
                ref collisionPoint
            );
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            return CheckBladeCollision(targetHitbox, Projectile.rotation);
        }

        // Do a similar collision check for tiles
        public void CutTilesForBlade(float rotation)
        {
            Vector2 start = Owner.MountedCenter;

            Vector2 end = start + rotation.ToRotationVector2() * (BLADE_LENGTH * Projectile.scale);

            Utils.PlotTileLine(start, end, 15f * Projectile.scale, DelegateMethods.CutTiles);
        }

        public override void CutTiles()
        {
            CutTilesForBlade(Projectile.rotation);
        }

        // We make it so that the projectile can only do damage in its release and unwind phases
        public override bool? CanDamage()
        {
            if (CurrentStage == AttackStage.Prepare)
                return false;
            return base.CanDamage();
        }

        public float GetSnipBladeRotation(bool paired)
        {
            if (!IsSnipping)
            {
                if (!paired)
                {
                    return InitialAngle + Projectile.spriteDirection * Progress;
                }

                return InitialAngle
                    + Projectile.spriteDirection * Progress
                    - Projectile.spriteDirection * MathHelper.ToRadians(10f);
            }

            if (CurrentStage == AttackStage.Prepare)
            {
                return paired ? InitialAngle - SNIPOPENANGLE : InitialAngle + SNIPOPENANGLE;
            }

            float t = MathHelper.Clamp(Progress, 0f, 1f);

            // 60 degrees open, then 5 degrees past the target.
            if (!paired)
            {
                return InitialAngle + MathHelper.Lerp(SNIPOPENANGLE, -SNIPOVERSHOOT, t);
            }

            return InitialAngle + MathHelper.Lerp(-SNIPOPENANGLE, SNIPOVERSHOOT, t);
        }

        private bool IsBossOrBossPart(NPC npc)
        {
            if (npc.boss)
                return true;

            if (npc.realLife >= 0 && npc.realLife < Main.maxNPCs)
            {
                NPC realLifeNPC = Main.npc[npc.realLife];

                return realLifeNPC.active && realLifeNPC.boss;
            }

            return false;
        }

        public void ModifyBladeHit(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.HitDirectionOverride = target.position.X > Owner.MountedCenter.X ? 1 : -1;

            if (CurrentAttack == AttackType.Spin)
            {
                modifiers.Knockback += 5;
            }

            if (CurrentAttack == AttackType.Snip)
            {
                modifiers.SetCrit();
                modifiers.ArmorPenetration += 10;
            }

            float maxHPcutoff = IsBossOrBossPart(target) ? 0.05f : 0.33f;

            if (target.life < target.lifeMax * maxHPcutoff)
            {
                modifiers.SetInstantKill();
            }
        }

        public void HandleBladeHit(NPC target, NPC.HitInfo hit)
        {
            if (target.life <= 0)
            {
                CombatText.NewText(target.getRect(), Color.Red, "Executed!", true);

                Owner.AddBuff(ModContent.BuffType<FrenziedDamageBuff>(), 120, false);
            }
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            ModifyBladeHit(target, ref modifiers);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            HandleBladeHit(target, hit);
        }

        // Function to easily set projectile and arm position
        public void SetSwordPosition()
        {
            // Update rotation directly from calculation
            Projectile.rotation = GetSnipBladeRotation(false);

            // Arm angle needs 90 degree offset for tModLoader's arm rotation space
            float armAngle = Projectile.rotation - MathHelper.ToRadians(90f);

            if (Owner.gravDir == -1f)
            {
                armAngle = Projectile.rotation + MathHelper.ToRadians(90f);
            }

            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, armAngle);

            Vector2 armPosition = Owner.GetFrontHandPosition(
                Player.CompositeArmStretchAmount.Full,
                armAngle
            );

            // Adjust for reverse gravity
            if (Owner.gravDir == -1f)
            {
                armPosition.Y = Owner.Bottom.Y + (Owner.position.Y - armPosition.Y);
            }

            armPosition.Y += Owner.gfxOffY;
            Projectile.Center = armPosition;

            Projectile.scale = Size * 1.2f * Owner.GetAdjustedItemScale(Owner.HeldItem);
            Owner.heldProj = Projectile.whoAmI;
        }

        private void ResetChildHitImmunity()
        {
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile projectile = Main.projectile[i];

                if (
                    !projectile.active
                    || projectile.owner != Projectile.owner
                    || projectile.type != ModContent.ProjectileType<ChildShearProjectile>()
                    || (int)projectile.ai[0] != Projectile.whoAmI
                )
                {
                    continue;
                }

                if (projectile.ModProjectile is ChildShearProjectile child)
                {
                    child.ResetHitImmunity();
                }
            }
        }

        // Function facilitating the taking out of the sword
        private void PrepareStrike()
        {
            Progress = WINDUP * SWINGRANGE * (1f - Timer / prepTime); // Calculates rotation from initial angle
            Size = MathHelper.SmoothStep(0, 1, Timer / prepTime); // Make sword slowly increase in size as we prepare to strike until it reaches max

            if (Timer >= prepTime)
            {
                if (CurrentAttack != AttackType.Snip)
                {
                    SoundEngine.PlaySound(SoundID.Item71); // Play sword sound here since playing it on spawn is too early
                }
                CurrentStage = AttackStage.Execute; // If attack is over prep time, we go to next stage
            }
        }

        // Function facilitating the first half of the swing
        private void ExecuteStrike()
        {
            if (CurrentAttack == AttackType.Swing)
            {
                Progress = MathHelper.SmoothStep(0, SWINGRANGE, (1f - UNWIND) * Timer / execTime);

                if (Timer >= execTime)
                {
                    CurrentStage = AttackStage.Unwind;
                }
            }
            else if (CurrentAttack == AttackType.Spin)
            {
                Progress = MathHelper.SmoothStep(
                    0,
                    SPINRANGE,
                    (1f - UNWIND / 2) * Timer / (execTime * SPINTIME)
                );

                if (Timer == (int)(execTime * SPINTIME * 3 / 4))
                {
                    SoundEngine.PlaySound(SoundID.Item71); // Play sword sound again
                    Projectile.ResetLocalNPCHitImmunity(); // Reset the local npc hit immunity for second half of spin
                    ResetChildHitImmunity();
                }

                if (Timer >= execTime * SPINTIME)
                {
                    CurrentStage = AttackStage.Unwind;
                }
            }
            else
            {
                float progress = MathHelper.Clamp(Timer / (execTime * SNIPTIME), 0f, 1f);

                // Hold the blades open, then slam them shut.
                Progress = progress * progress * progress * progress;

                if (Timer >= execTime * SNIPTIME)
                {
                    SoundEngine.PlaySound(SoundID.Item71);
                    SoundEngine.PlaySound(SoundID.NPCDeath43);

                    CurrentStage = AttackStage.Unwind;
                }
            }
        }

        // Function facilitating the latter half of the swing where the sword disappears
        private void UnwindStrike()
        {
            if (CurrentAttack == AttackType.Swing)
            {
                Progress = MathHelper.SmoothStep(
                    0,
                    SWINGRANGE,
                    (1f - UNWIND) + UNWIND * Timer / hideTime
                );
                Size = 1f - MathHelper.SmoothStep(0, 1, Timer / hideTime); // Make sword slowly decrease in size as we end the swing to make a smooth hiding animation

                if (Timer >= hideTime)
                {
                    Projectile.Kill();
                }
            }
            else if (CurrentAttack == AttackType.Spin)
            {
                Progress = MathHelper.SmoothStep(
                    0,
                    SPINRANGE,
                    (1f - UNWIND / 2) + UNWIND / 2 * Timer / (hideTime * SPINTIME / 2)
                );
                Size = 1f - MathHelper.SmoothStep(0, 1, Timer / (hideTime * SPINTIME / 2));

                if (Timer >= hideTime * SPINTIME / 2)
                {
                    Projectile.Kill();
                }
            }
            else
            {
                // Snip blades have already finished closing.
                // Keep them at their final positions while fading out.
                Size = 1f - MathHelper.SmoothStep(0f, 1f, Timer / (hideTime * SNIPTIME / 2f));

                if (Timer >= hideTime * SNIPTIME / 2f)
                {
                    Projectile.Kill();
                }
            }
        }
    }
}
