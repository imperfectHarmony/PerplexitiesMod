using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Content.Projectiles
{
    public class SilverSeeker : ModProjectile
    {
        public override string Texture =>
            "Terraria/Images/Projectile_" + ProjectileID.PiercingStarlight;

        // time before slug begins homing
        private const int LaunchTime = 18;

        // maximum distance at which the slug can find an enemy
        private const float HomingRange = 900f;

        // max speed of the seeker.
        private const float MaxSpeed = 14f;

        // how strongly the slug turns toward its target
        private const float TurnStrength = 0.10f;

        public override void SetDefaults()
        {
            Projectile.width = 10;
            Projectile.height = 10;

            Projectile.friendly = true;
            Projectile.hostile = false;

            Projectile.DamageType = DamageClass.Ranged;

            Projectile.penetrate = 2;

            Projectile.timeLeft = 180;

            Projectile.tileCollide = false;

            Projectile.ignoreWater = true;

            Projectile.extraUpdates = 3;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 5;
        }

        public override void AI()
        {
            // ai[0] = launch timer
            // ai[1] = target NPC index

            // point the sprite in the direction it is travelling
            if (Projectile.velocity.LengthSquared() > 0.01f)
            {
                Projectile.rotation = Projectile.velocity.ToRotation();
            }

            // launching

            if (Projectile.ai[0] < LaunchTime)
            {
                Projectile.ai[0]++;

                // still emit light/particles during launch
                AddVisuals();

                return;
            }

            // target acquiring
            NPC target = null;

            int targetIndex = (int)Projectile.ai[1];

            if (targetIndex >= 0 && targetIndex < Main.maxNPCs)
            {
                NPC npc = Main.npc[targetIndex];

                if (npc.active && !npc.friendly && !npc.dontTakeDamage && npc.lifeMax > 5)
                {
                    target = npc;
                }
            }

            // if our original target died, find another one
            if (target == null)
            {
                target = FindTarget();

                if (target != null)
                {
                    Projectile.ai[1] = target.whoAmI;
                    Projectile.netUpdate = true;
                }
            }

            if (target != null)
            {
                Vector2 toTarget = target.Center - Projectile.Center;

                if (toTarget.LengthSquared() > 0.01f)
                {
                    Vector2 desiredVelocity = toTarget.SafeNormalize(Vector2.Zero) * MaxSpeed;

                    // gradually turn toward target.
                    Projectile.velocity = Vector2.Lerp(
                        Projectile.velocity,
                        desiredVelocity,
                        TurnStrength
                    );
                }

                // keep minimum speed.
                if (Projectile.velocity.Length() < 6f)
                {
                    Projectile.velocity = Projectile.velocity.SafeNormalize(Vector2.Zero) * 6f;
                }

                // keep maximum speed.
                if (Projectile.velocity.Length() > MaxSpeed)
                {
                    Projectile.velocity =
                        Projectile.velocity.SafeNormalize(Vector2.Zero) * MaxSpeed;
                }
            }

            AddVisuals();
        }

        private void AddVisuals()
        {
            // silver-white light
            Lighting.AddLight(Projectile.Center, 0.65f, 0.65f, 0.75f);

            // silver particles
            if (Main.rand.NextBool(3))
            {
                Dust dust = Dust.NewDustDirect(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.SilverFlame,
                    0f,
                    0f,
                    150,
                    Color.White,
                    0.8f
                );

                dust.noGravity = true;
                dust.velocity *= 0.2f;
            }
        }

        public override void OnKill(int timeLeft)
        {
            if (Main.rand.NextBool(3))
            {
                Dust dust = Dust.NewDustDirect(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.SilverFlame,
                    0f,
                    0f,
                    150,
                    Color.White,
                    0.8f
                );

                dust.noGravity = true;
                dust.velocity *= 0.2f;
            }
        }

        private NPC FindTarget()
        {
            NPC bestTarget = null;
            float bestDistance = HomingRange;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!npc.active)
                    continue;

                if (npc.friendly)
                    continue;

                if (npc.dontTakeDamage)
                    continue;

                if (npc.lifeMax <= 5)
                    continue;

                float distance = Vector2.Distance(Projectile.Center, npc.Center);

                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    bestTarget = npc;
                }
            }

            return bestTarget;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;

            Vector2 origin = texture.Size() / 2f;

            // number of afterimages.
            const int TrailLength = 10;

            // draw the trail behind the seeker.
            for (int i = TrailLength; i > 0; i--)
            {
                float progress = i / (float)TrailLength;

                // position further back along the projectile's velocity
                Vector2 position =
                    Projectile.Center - Projectile.velocity.SafeNormalize(Vector2.Zero) * i * 3f;

                // fade toward the end of the trail
                float opacity = (1f - progress) * 0.65f;

                // make the trail slightly smaller toward the back
                float scale = Projectile.scale * (1f - progress * 0.4f);

                Color trailColor = Color.Lerp(Color.White, Color.Silver, progress) * opacity;

                Main.EntitySpriteDraw(
                    texture,
                    position - Main.screenPosition,
                    null,
                    trailColor,
                    Projectile.rotation,
                    origin,
                    scale,
                    SpriteEffects.None,
                    0
                );
            }

            // draw the actual seeker on top.
            Main.EntitySpriteDraw(
                texture,
                Projectile.Center - Main.screenPosition,
                null,
                Color.White,
                Projectile.rotation,
                origin,
                Projectile.scale,
                SpriteEffects.None,
                0
            );

            return false;
        }

        public override bool? CanHitNPC(NPC target)
        {
            if (Projectile.localAI[0] == 0f)
            {
                int intendedTarget = (int)Projectile.ai[1];

                if (target.whoAmI != intendedTarget)
                    return false;
            }

            return null;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            int intendedTarget = (int)Projectile.ai[1];

            if (target.whoAmI == intendedTarget)
            {
                Projectile.localAI[0] = 1f;
            }
        }
    }
}
