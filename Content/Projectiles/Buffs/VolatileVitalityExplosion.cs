using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OddModName.Content.Buffs.UnstableConcoctions;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using static OddModName.Content.Buffs.UnstableConcoctions.VolatileVitality;

namespace OddModName.Content.Projectiles
{
    public class VolatileVitalityExplosion : ModProjectile
    {
        public override string Texture =>
            "Terraria/Images/Projectile_" + ProjectileID.SolarWhipSwordExplosion;

        private static readonly string[] VolatileDeathMessages =
        {
            "Mods.OddModName.DeathReasons.VolatileVitality1",
            "Mods.OddModName.DeathReasons.VolatileVitality2",
            "Mods.OddModName.DeathReasons.VolatileVitality3",
            "Mods.OddModName.DeathReasons.VolatileVitality4",
        };

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = Main.projFrames[ProjectileID.SolarWhipSwordExplosion];
        }

        public override void SetDefaults()
        {
            Projectile.width = 160;
            Projectile.height = 160;

            Projectile.friendly = true;
            Projectile.hostile = false;

            Projectile.penetrate = -1;
            Projectile.timeLeft = 20;

            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.DamageType = DamageClass.Generic;
            Projectile.knockBack = 12f;
        }

        public override void OnSpawn(IEntitySource source)
        {
            // Big explosion cloud.
            for (int i = 0; i < 60; i++)
            {
                Dust dust = Dust.NewDustDirect(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.Torch
                );

                dust.velocity *= 3f;
                dust.scale *= 2f;
            }

            // Extra smoke/fire.
            for (int i = 0; i < 25; i++)
            {
                Dust dust = Dust.NewDustDirect(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.Smoke
                );

                dust.velocity *= 2f;
                dust.scale *= 1.5f;
            }

            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);

            Player player = Main.player[Projectile.owner];

            if (player.active && !player.dead)
            {
                string deathMessage = Main.rand.NextFromList(VolatileDeathMessages);
                PlayerDeathReason reason = PlayerDeathReason.ByCustomReason(
                    NetworkText.FromKey(deathMessage, player.name)
                );

                int selfDamage = Math.Max(1, (int)(Projectile.damage * 0.5f));

                int oldImmuneTime = player.immuneTime;
                bool oldImmune = player.immune;

                player.immune = false;
                player.immuneTime = 0;

                VolatileVitalityPlayer modPlayer =
                    player.GetModPlayer<VolatileVitality.VolatileVitalityPlayer>();

                modPlayer.VolatileExplosionDamage = true;

                player.Hurt(
                    reason,
                    selfDamage,
                    0,
                    quiet: false,
                    cooldownCounter: ImmunityCooldownID.General,
                    dodgeable: false
                );

                player.immune = oldImmune;
                player.immuneTime = oldImmuneTime;
            }
        }

        public override void AI()
        {
            // Animate the Flames spritesheet.
            if (++Projectile.frameCounter >= 2)
            {
                Projectile.frameCounter = 0;
                Projectile.frame++;

                if (Projectile.frame >= Main.projFrames[Type])
                    Projectile.frame = 0;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets
                .Projectile[ProjectileID.SolarWhipSwordExplosion]
                .Value;

            int frameCount = Main.projFrames[Type];

            Rectangle frame = texture.Frame(1, frameCount, 0, Projectile.frame);

            Vector2 origin = frame.Size() / 2f;

            Main.EntitySpriteDraw(
                texture,
                Projectile.Center - Main.screenPosition,
                frame,
                lightColor,
                0f,
                origin,
                1f,
                SpriteEffects.None,
                0
            );

            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Vector2 direction = Projectile.DirectionTo(target.Center);

            // Make sure we have a valid direction.
            if (direction == Vector2.Zero)
                direction = Vector2.UnitY;

            target.velocity += direction * 12f;
        }

        public override bool CanHitPlayer(Player target)
        {
            return target.whoAmI == Projectile.owner;
        }
    }
}
