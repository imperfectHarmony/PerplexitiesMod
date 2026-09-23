using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace OddModName.Content.Projectiles.Weapons
{
    public class ChildShearProjectile : ModProjectile
    {
        private float ROTATION_OFFSET = -MathHelper.ToRadians(10f);

        public override string Texture =>
            "OddModName/Content/Projectiles/Weapons/Melee/HunterShearProjectile";

        private MasterShearProjectile Parent
        {
            get
            {
                if (Projectile.ai[0] < 0)
                    return null;

                Projectile parentProjectile = Main.projectile[(int)Projectile.ai[0]];

                if (
                    !parentProjectile.active
                    || parentProjectile.ModProjectile is not MasterShearProjectile parent
                )
                {
                    return null;
                }

                return parent;
            }
        }

        public override void SetDefaults()
        {
            Projectile.width = 76;
            Projectile.height = 70;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 2;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.ownerHitCheck = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            MasterShearProjectile parent = Parent;

            if (parent == null)
            {
                Projectile.Kill();
                return;
            }

            // Ask the master projectile for the paired blade's rotation.
            Projectile.rotation = parent.IsSnipping
                ? parent.GetSnipBladeRotation(true)
                : parent.Projectile.rotation + ROTATION_OFFSET;

            // Both debug blades originate from the player's center.
            Projectile.Center = parent.Projectile.Center;

            // Mirror the sprite.
            Projectile.spriteDirection = parent.Projectile.spriteDirection;

            // Follow its scale.
            Projectile.scale = parent.Projectile.scale;

            // Stay alive as long as the parent exists.
            Projectile.timeLeft = 2;

            SpawnEnergyDust();
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;

            MasterShearProjectile parent = Parent;
            if (parent == null)
                return false;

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

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            MasterShearProjectile parent = Parent;

            if (parent == null)
                return false;

            return parent.CheckBladeCollision(targetHitbox, Projectile.rotation);
        }

        public override void CutTiles()
        {
            MasterShearProjectile parent = Parent;

            if (parent == null)
                return;

            parent.CutTilesForBlade(Projectile.rotation);
        }

        public override bool? CanDamage()
        {
            MasterShearProjectile parent = Parent;

            if (parent == null)
                return false;

            return !parent.IsPrepping;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            MasterShearProjectile parent = Parent;

            if (parent == null)
                return;

            parent.HandleBladeHit(target, hit);
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            MasterShearProjectile parent = Parent;

            if (parent == null)
                return;

            parent.ModifyBladeHit(target, ref modifiers);
        }

        private void SpawnEnergyDust()
        {
            MasterShearProjectile parent = Parent;

            if (parent == null)
                return;

            parent.SpawnBladeDust(Projectile.rotation);

            Lighting.AddLight(Projectile.Center, 0.03f, 0.15f, 0.22f);
        }

        public void ResetHitImmunity()
        {
            Projectile.ResetLocalNPCHitImmunity();
        }
    }
}
