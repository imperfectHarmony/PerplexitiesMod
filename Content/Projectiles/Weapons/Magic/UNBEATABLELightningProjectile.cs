using System;
using Microsoft.Xna.Framework;
using OddModName.Content.Buffs;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Common.Projectiles
{
    public class UNBEATABLELightningProjectile : ModProjectile
    {
        private const int Lifetime = 20;
        private const float ChainRange = 450f;
        private const int MaxJumps = 2;
        private const float ChainDamageMultiplier = 0.75f;

        public override string Texture => "Terraria/Images/Projectile_0";

        public override void SetDefaults()
        {
            Projectile.width = 8;
            Projectile.height = 8;

            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;

            Projectile.hostile = false;

            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.timeLeft = Lifetime;
            Projectile.alpha = 255;
        }

        public override void AI()
        {
            int targetIndex = (int)Projectile.ai[0];

            if (targetIndex < 0 || targetIndex >= Main.maxNPCs)
            {
                Projectile.Kill();
                return;
            }

            NPC target = Main.npc[targetIndex];

            if (!target.active || target.friendly || target.dontTakeDamage)
            {
                Projectile.Kill();
                return;
            }

            Vector2 direction = target.Center - Projectile.Center;

            if (direction.LengthSquared() < 16f)
            {
                Projectile.Kill();
                return;
            }

            direction.Normalize();

            Projectile.velocity = direction * 30f;

            SpawnElectricDust(Projectile.Center, target.Center);
        }

        private void SpawnElectricDust(Vector2 start, Vector2 end)
        {
            Vector2 difference = end - start;
            float length = difference.Length();

            if (length <= 0f)
                return;

            Vector2 direction = difference / length;

            int dustCount = Math.Max(1, (int)(length / 12f));

            for (int i = 0; i < dustCount; i++)
            {
                float progress = (i + Main.rand.NextFloat()) / dustCount;

                Vector2 position = Vector2.Lerp(start, end, progress);

                position += Main.rand.NextVector2Circular(5f, 5f);

                Dust dust = Dust.NewDustPerfect(
                    position,
                    DustID.Electric,
                    Vector2.Zero,
                    100,
                    Color.DeepSkyBlue,
                    1.1f
                );

                dust.noGravity = true;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<EnhancedElectrifiedDebuff>(), 600);

            int jumps = (int)Projectile.ai[1];

            // We've reached the maximum number of jumps.
            if (jumps >= MaxJumps)
                return;

            if (Projectile.owner != Main.myPlayer)
                return;

            NPC nextTarget = FindNextTarget(target);

            if (nextTarget == null)
                return;

            Projectile.NewProjectile(
                Projectile.GetSource_FromThis(),
                target.Center,
                Vector2.Zero,
                Type,
                (int)(Projectile.damage * ChainDamageMultiplier),
                0f,
                Projectile.owner,
                nextTarget.whoAmI,
                jumps + 1,
                target.whoAmI
            );
        }

        private NPC FindNextTarget(NPC currentTarget)
        {
            NPC closest = null;
            float closestDistance = ChainRange;

            int previousTarget = (int)Projectile.ai[2];

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (
                    !npc.active
                    || !npc.CanBeChasedBy(this)
                    || npc.whoAmI == currentTarget.whoAmI
                    || npc.whoAmI == previousTarget
                )
                {
                    continue;
                }

                float distance = Vector2.Distance(currentTarget.Center, npc.Center);

                if (distance < closestDistance)
                {
                    closest = npc;
                    closestDistance = distance;
                }
            }

            return closest;
        }
    }
}
