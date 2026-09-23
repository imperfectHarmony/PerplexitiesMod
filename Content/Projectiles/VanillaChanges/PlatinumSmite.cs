using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OddModName.Content.Buffs.Negative;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Content.Projectiles.VanillaChanges
{
    public class PlatinumSmite : ModProjectile
    {
        public override string Texture =>
            "Terraria/Images/Projectile_" + ProjectileID.FairyQueenRangedItemShot;

        private const int TelegraphTime = 60;
        private const float SpawnHeight = 120f;
        private const float SmiteSpeed = 60f;

        public override void SetDefaults()
        {
            // texture is pointing horizontally right and is 102x18
            // but we draw at 1/2 scale so
            Projectile.width = 9;
            Projectile.height = 51;

            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.penetrate = -1;

            Projectile.timeLeft = 120;

            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.DamageType = DamageClass.Generic;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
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

            Projectile.ai[1]++;

            if (Main.netMode != NetmodeID.Server)
            {
                float intensity = Projectile.ai[1] < TelegraphTime ? 0.5f : 1.5f;
                Lighting.AddLight(Projectile.Center, intensity, intensity * 0.9f, intensity * 0.7f);
            }

            if (Projectile.ai[1] == 1 && Main.netMode != NetmodeID.Server)
            {
                SoundEngine.PlaySound(SoundID.Item29, Projectile.Center);
            }

            if (Projectile.ai[1] < TelegraphTime)
            {
                Projectile.Center = target.Center - new Vector2(0f, SpawnHeight);
                Projectile.velocity = Vector2.Zero;

                if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(3))
                {
                    Dust dust = Dust.NewDustDirect(
                        Projectile.position,
                        Projectile.width,
                        Projectile.height,
                        DustID.GemDiamond
                    );

                    dust.noGravity = true;
                    dust.scale = 1.2f;
                    dust.velocity *= 0.3f;
                }

                return;
            }

            if (Projectile.ai[1] == TelegraphTime && Main.netMode != NetmodeID.Server)
            {
                SoundEngine.PlaySound(SoundID.Item9, Projectile.Center);
            }

            Projectile.Center = new Vector2(target.Center.X, Projectile.Center.Y);
            Projectile.velocity = Vector2.UnitY * SmiteSpeed;

            if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(2))
            {
                Dust dust = Dust.NewDustDirect(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.GemDiamond
                );

                dust.noGravity = true;
                dust.scale = 1.4f;
                dust.velocity *= 0.1f;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Main.netMode != NetmodeID.Server)
            {
                SoundEngine.PlaySound(SoundID.Item20, target.Center);
            }

            target.AddBuff(ModContent.BuffType<ExposedDebuff>(), 300);

            int targetIndex = (int)Projectile.ai[0];

            if (target.whoAmI == targetIndex)
            {
                Projectile.Kill();
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = Terraria
                .GameContent
                .TextureAssets
                .Projectile[Projectile.type]
                .Value;

            Vector2 origin = texture.Size() / 2f;

            Main.EntitySpriteDraw(
                texture,
                Projectile.Center - Main.screenPosition,
                null,
                lightColor,
                MathHelper.PiOver2,
                origin,
                0.5f,
                SpriteEffects.None,
                0
            );

            return false;
        }

        public override bool? CanHitNPC(NPC target)
        {
            return Projectile.velocity.Y > 0f;
        }
    }
}
