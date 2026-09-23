using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Content.Projectiles.VanillaChanges
{
    public class TinSword : ModProjectile
    {
        public override string Texture => "Terraria/Images/Gore_408"; // rust bones skeleton sword

        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 42;

            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
            Projectile.netImportant = true;
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];

            if (!player.active || player.dead)
            {
                Projectile.Kill();
                return;
            }

            // shard's ai[0] is its orbital slot.
            int slot = (int)Projectile.ai[0];

            const float orbitRadius = 60f;
            const float orbitSpeed = 0.12f;

            float angle = Main.GameUpdateCount * orbitSpeed + MathHelper.TwoPi * slot / 3f;

            Vector2 offset = angle.ToRotationVector2() * orbitRadius;

            Projectile.Center = player.Center + offset;

            Projectile.rotation = angle + MathHelper.PiOver2;

            Projectile.timeLeft = 2;
        }

        public override void OnSpawn(IEntitySource source)
        {
            SpawnDust();
        }

        private void SpawnDust()
        {
            for (int i = 0; i < 12; i++)
            {
                Dust dust = Dust.NewDustDirect(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.Tin
                );

                dust.velocity *= 1.5f;
                dust.scale = Main.rand.NextFloat(0.8f, 1.2f);
                dust.noGravity = true;
            }
        }

        public override void OnKill(int timeLeft)
        {
            SpawnDust();
        }
    }
}
