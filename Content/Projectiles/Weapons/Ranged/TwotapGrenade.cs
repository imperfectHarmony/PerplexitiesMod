using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Content.Projectiles
{
    public class TwotapGrenade : ModProjectile
    {
        private const float ExplosionRadius = 150f;
        private bool hasBounced;

        public override string Texture =>
            "Terraria/Images/Projectile_" + ProjectileID.ClusterGrenadeII;

        public override void SetDefaults()
        {
            Projectile.width = 18;
            Projectile.height = 18;

            Projectile.friendly = true;
            Projectile.hostile = false;

            Projectile.DamageType = DamageClass.Ranged;

            Projectile.penetrate = 1;
            Projectile.timeLeft = 300;

            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;

            Projectile.aiStyle = 0;
        }

        public override void AI()
        {
            // Gravity
            Projectile.velocity.Y += 0.20f;

            // Slight air resistance
            Projectile.velocity *= 0.99f;

            Projectile.rotation += Projectile.velocity.X * 0.1f;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!CanHitExplosionTarget(npc))
                    continue;

                if (!Projectile.Hitbox.Intersects(npc.Hitbox))
                    continue;

                Projectile.Kill();
                break;
            }
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (hasBounced)
            {
                Projectile.Kill();
                return false;
            }

            hasBounced = true;

            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = -oldVelocity.X * 0.5f;

            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = -oldVelocity.Y * 0.6f;

            return false;
        }

        public override bool? CanDamage()
        {
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            SpawnExplosionEffects();

            SoundEngine.PlaySound(SoundID.Item45, Projectile.Center);

            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                Explode();
            }
        }

        private void SpawnExplosionEffects()
        {
            Lighting.AddLight(Projectile.Center, 1.5f, 0.7f, 0.2f);

            for (int i = 0; i < 30; i++)
            {
                Vector2 velocity = Main.rand.NextVector2Circular(6f, 6f);

                Dust dust = Dust.NewDustPerfect(
                    Projectile.Center,
                    DustID.Smoke,
                    velocity,
                    100,
                    Color.Gray,
                    1.5f
                );

                dust.noGravity = true;
            }

            for (int i = 0; i < 12; i++)
            {
                Vector2 velocity = Main.rand.NextVector2Circular(10f, 10f);

                Dust dust = Dust.NewDustPerfect(
                    Projectile.Center,
                    DustID.Torch,
                    velocity,
                    0,
                    Color.OrangeRed,
                    Main.rand.NextFloat(1.5f, 2.5f)
                );

                dust.noGravity = true;
            }

            for (int i = 0; i < 20; i++)
            {
                Vector2 velocity = Main.rand.NextVector2Circular(4f, 4f);

                Dust dust = Dust.NewDustPerfect(
                    Projectile.Center,
                    DustID.Smoke,
                    velocity,
                    100,
                    Color.DarkGray,
                    Main.rand.NextFloat(1f, 2f)
                );

                dust.noGravity = true;
            }
        }

        private void Explode()
        {
            int explosionDamage = Projectile.damage;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!CanHitExplosionTarget(npc))
                    continue;

                if (!IsInsideExplosion(npc))
                    continue;

                NPC.HitInfo hit = new NPC.HitInfo
                {
                    Damage = GetExplosionDamage(npc, explosionDamage),
                    Knockback = Projectile.knockBack,
                    HitDirection = npc.Center.X >= Projectile.Center.X ? 1 : -1,
                };

                npc.StrikeNPC(hit);

                npc.AddBuff(BuffID.Ichor, 180);
                npc.AddBuff(BuffID.Oiled, 600);
            }
        }

        private bool CanHitExplosionTarget(NPC npc)
        {
            return npc.active && !npc.friendly && !npc.dontTakeDamage;
        }

        private int GetExplosionDamage(NPC npc, int baseDamage)
        {
            if (npc.type == NPCID.TheDestroyerBody || npc.type == NPCID.EaterofWorldsBody)
            {
                return (int)(baseDamage * 0.9f);
            }

            return baseDamage;
        }

        private bool IsInsideExplosion(NPC npc)
        {
            Vector2 closestPoint = Vector2.Clamp(
                Projectile.Center,
                npc.position,
                npc.position + npc.Size
            );

            return Vector2.DistanceSquared(Projectile.Center, closestPoint)
                <= ExplosionRadius * ExplosionRadius;
        }
    }
}
