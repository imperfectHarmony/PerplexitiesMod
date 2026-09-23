using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using OddModName.Content.Projectiles;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace OddModName.Content.Items.VanillaArmorChanges
{
    public class Silver : VanillaArmorChange
    {
        public override int? HeadPieceID => ItemID.SilverHelmet;
        public override int? BodyPieceID => ItemID.SilverChainmail;
        public override int? LegPieceID => ItemID.SilverGreaves;

        public override string ArmorSetName => "Silver";

        // =================
        // individual consts
        // =================
        public const int SilverSeekerDamage = 7;

        public const int DamagePerSeeker = 20;

        // =================
        // individual pieces
        // =================

        public override void ModifyHeadPiece(Item item)
        {
            item.defense = 4;
        }

        public override void ModifyBodyPiece(Item item)
        {
            item.defense = 5;
        }

        public override void ModifyLegPiece(Item item)
        {
            item.defense = 4;
        }

        public override void ApplyHeadPieceEffect(Player player)
        {
            player.GetDamage(DamageClass.Generic) += 0.02f;
        }

        public override void ApplyBodyPieceEffect(Player player)
        {
            player.GetDamage(DamageClass.Generic) += 0.02f;
        }

        public override void ApplyLegPieceEffect(Player player)
        {
            player.GetDamage(DamageClass.Generic) += 0.02f;
        }

        public override void ModifyHeadPieceTooltip(Item item, List<TooltipLine> tooltips)
        {
            int defenseIndex = tooltips.FindIndex(x => x.Name == "Defense");

            if (defenseIndex < 0)
                return;

            tooltips.Insert(
                defenseIndex + 1,
                new TooltipLine(
                    Mod,
                    "SilverDamage",
                    Language.GetTextValue("Mods.OddModName.CommonItemTooltip.SilverDamage", 2)
                )
            );
        }

        public override void ModifyBodyPieceTooltip(Item item, List<TooltipLine> tooltips)
        {
            int defenseIndex = tooltips.FindIndex(x => x.Name == "Defense");

            if (defenseIndex < 0)
                return;

            tooltips.Insert(
                defenseIndex + 1,
                new TooltipLine(
                    Mod,
                    "SilverDamage",
                    Language.GetTextValue("Mods.OddModName.CommonItemTooltip.SilverDamage", 2)
                )
            );
        }

        public override void ModifyLegPieceTooltip(Item item, List<TooltipLine> tooltips)
        {
            int defenseIndex = tooltips.FindIndex(x => x.Name == "Defense");

            if (defenseIndex < 0)
                return;

            tooltips.Insert(
                defenseIndex + 1,
                new TooltipLine(
                    Mod,
                    "CopperCrit",
                    Language.GetTextValue("Mods.OddModName.CommonItemTooltip.SilverDamage", 2)
                )
            );
        }

        // =================
        // hit effects
        // =================

        public override void OnHitNPCWithItem(
            Player player,
            Item item,
            NPC target,
            NPC.HitInfo hit,
            int damageDone
        )
        {
            if (!IsWearingEntireSet(player))
                return;

            if (!hit.Crit)
                return;

            ShootSilverSeekers(player, target, damageDone);
        }

        public override void OnHitNPCWithProj(
            Player player,
            Projectile projectile,
            NPC target,
            NPC.HitInfo hit,
            int damageDone
        )
        {
            if (!IsWearingEntireSet(player))
                return;

            if (projectile.type == ModContent.ProjectileType<SilverSeeker>())
            {
                return;
            }

            ShootSilverSeekers(player, target, damageDone);
        }

        private void ShootSilverSeekers(Player player, NPC target, int damageDone)
        {
            if (Main.myPlayer != player.whoAmI)
                return;

            int seekerCount = damageDone / (DamagePerSeeker);
            seekerCount = Math.Clamp(seekerCount, 0, 2);

            if (seekerCount <= 0)
                return;

            for (int i = 0; i < seekerCount; i++)
            {
                SpawnSilverSeekers(player, target);
            }
        }

        private void SpawnSilverSeekers(Player player, NPC target)
        {
            // direction the player is aiming.
            Vector2 aim = player.DirectionTo(Main.MouseWorld);

            // behind player aim
            Vector2 backwards = -aim;

            // perpendicular direction to the aim
            Vector2 side = new Vector2(-aim.Y, aim.X);

            // randomly launch to either side of the aim
            float sideAmount = Main.rand.NextFloat(-1.0f, 1.0f);

            Vector2 launchDirection = (backwards + side * sideAmount).SafeNormalize(Vector2.UnitX);

            Vector2 velocity = launchDirection * 12f;

            // spawn slightly in front of the player
            Vector2 spawnPosition = player.Center - launchDirection * 20f;

            Projectile.NewProjectile(
                player.GetSource_OnHit(target),
                spawnPosition,
                velocity,
                ModContent.ProjectileType<SilverSeeker>(),
                SilverSeekerDamage,
                0f,
                player.whoAmI,
                // ai[0] = launch timer
                0f,
                // ai[1] = target NPC index
                target.whoAmI,
                // ai[2] unused
                0f
            );

            SoundEngine.PlaySound(SoundID.Item9, player.Center);
        }
    }
}
