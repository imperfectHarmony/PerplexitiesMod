using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Content.Projectiles
{
    public class TwotapSlug : ModProjectile
    {
        public override string Texture =>
            "Terraria/Images/Projectile_" + ProjectileID.BulletHighVelocity;

        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.BulletHighVelocity);
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.penetrate = -1;
            AIType = ProjectileID.BulletHighVelocity;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.BrokenArmor, 600);
            target.AddBuff(BuffID.OnFire3, 600);
            target.AddBuff(BuffID.Oiled, 600);
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return Color.Orange;
        }

        public override void AI()
        {
            base.AI();

            Lighting.AddLight(Projectile.Center, 1f, 0.5f, 0f);

            if (Main.rand.NextBool(3))
            {
                Dust dust = Dust.NewDustDirect(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.Flare,
                    0f,
                    0f,
                    100,
                    default,
                    1f
                );
                dust.noGravity = true;
                dust.velocity *= 0.2f;
            }
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.ArmorPenetration += 20;
        }
    }
}
