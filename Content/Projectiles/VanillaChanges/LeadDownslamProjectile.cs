using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Content.Items.VanillaArmorChanges
{
    public class LeadDownslamProjectile : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_0";

        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 40;

            Projectile.friendly = true;
            Projectile.penetrate = -1;

            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.hide = true;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 15;
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];

            if (!player.active || player.dead)
            {
                Projectile.Kill();
                return;
            }

            Projectile.timeLeft = 2;
            Projectile.Center = player.Center;

            if (Main.netMode == NetmodeID.Server)
                return;

            // fire n smoke
            if (Main.rand.NextBool(2))
            {
                Dust smoke = Dust.NewDustPerfect(
                    Projectile.Center + new Vector2(Main.rand.NextFloat(-10f, 10f), 15f),
                    DustID.Smoke,
                    new Vector2(Main.rand.NextFloat(-1f, 1f), Main.rand.NextFloat(2f, 5f))
                );

                smoke.noGravity = true;
                smoke.scale = Main.rand.NextFloat(0.8f, 1.4f);
            }

            if (Main.rand.NextBool(2))
            {
                Dust flame = Dust.NewDustPerfect(
                    Projectile.Center + new Vector2(Main.rand.NextFloat(-8f, 8f), 12f),
                    DustID.Torch,
                    new Vector2(Main.rand.NextFloat(-1f, 1f), Main.rand.NextFloat(2f, 4f))
                );

                flame.noGravity = true;
                flame.scale = Main.rand.NextFloat(0.7f, 1.2f);
            }
        }

        public override bool? CanHitNPC(NPC target)
        {
            return true;
        }
    }
}
