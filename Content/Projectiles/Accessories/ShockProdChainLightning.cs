using Microsoft.Xna.Framework;
using OddModName.Content.Buffs;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Common.Projectiles
{
    public class ShockProdChainLightning : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_0";

        public override void SetDefaults()
        {
            Projectile.width = 12;
            Projectile.height = 12;

            Projectile.friendly = true;
            Projectile.hostile = false;

            Projectile.penetrate = 1;
            Projectile.timeLeft = 60;

            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.DamageType = DamageClass.Generic;

            Projectile.alpha = 255;
            Projectile.extraUpdates = 2;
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

            if (direction.Length() < 10f)
            {
                Projectile.Kill();
                return;
            }

            direction.Normalize();
            Projectile.velocity = direction * 20f;

            // Small electric trail.
            Dust dust = Dust.NewDustDirect(
                Projectile.position,
                Projectile.width,
                Projectile.height,
                DustID.Electric
            );

            dust.noGravity = true;
            dust.velocity *= 0.2f;
        }

        // can recursively spawn more lightning bolts, though spawned bolts cannot recursion
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<EnhancedElectrifiedDebuff>(), 600);

            if (Projectile.owner != Main.myPlayer)
                return;

            // if crit, spawn non recursive lightning
            if (hit.Crit)
            {
                NPC bonusTarget = FindNextTarget(target);

                if (bonusTarget != null)
                {
                    Projectile.NewProjectile(
                        Projectile.GetSource_FromThis(),
                        target.Center,
                        Vector2.Zero,
                        ModContent.ProjectileType<ShockProdChainLightningNoRecursion>(),
                        (int)(Projectile.damage * 0.75f),
                        0f,
                        Projectile.owner,
                        bonusTarget.whoAmI,
                        target.whoAmI
                    );
                }

                CombatText.NewText(target.getRect(), Color.Cyan, "Bonus zap!");
            }

            int jumps = (int)Projectile.ai[2];

            if (jumps >= 4)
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
                ModContent.ProjectileType<ShockProdChainLightning>(),
                (int)(Projectile.damage * 0.75f),
                0f,
                Projectile.owner,
                nextTarget.whoAmI,
                target.whoAmI,
                jumps + 1
            );
        }

        private NPC FindNextTarget(NPC currentTarget)
        {
            NPC closest = null;
            float closestDistance = 450f;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (
                    !npc.active
                    || npc.friendly
                    || npc.dontTakeDamage
                    || npc.whoAmI == currentTarget.whoAmI
                    || npc.whoAmI == (int)Projectile.ai[1]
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

        public override bool? CanHitNPC(NPC target)
        {
            int targetIndex = (int)Projectile.ai[0];

            if (target.whoAmI != targetIndex)
                return false;

            return true;
        }
    }
}
