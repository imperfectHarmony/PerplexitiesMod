using System.Collections.Generic;
using Microsoft.Xna.Framework;
using OddModName.Common.Projectiles;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace OddModName.Content.Items.VanillaArmorChanges
{
    public class CopperArmorChange : VanillaArmorChange
    {
        public override int? HeadPieceID => ItemID.CopperHelmet;
        public override int? BodyPieceID => ItemID.CopperChainmail;
        public override int? LegPieceID => ItemID.CopperGreaves;

        public override string ArmorSetName => "Copper";

        // =================
        // individual pieces
        // =================

        public override void ModifyHeadPiece(Item item)
        {
            item.defense = 3;
        }

        public override void ModifyBodyPiece(Item item)
        {
            item.defense = 4;
        }

        public override void ModifyLegPiece(Item item)
        {
            item.defense = 3;
        }

        public override void ApplyHeadPieceEffect(Player player)
        {
            player.GetCritChance(DamageClass.Generic) += 3;
        }

        public override void ApplyBodyPieceEffect(Player player)
        {
            player.GetCritChance(DamageClass.Generic) += 3;
        }

        public override void ApplyLegPieceEffect(Player player)
        {
            player.GetCritChance(DamageClass.Generic) += 3;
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
                    "CopperCrit",
                    Language.GetTextValue("Mods.OddModName.CommonItemTooltip.CopperCrit", 3)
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
                    "CopperCrit",
                    Language.GetTextValue("Mods.OddModName.CommonItemTooltip.CopperCrit", 3)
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
                    Language.GetTextValue("Mods.OddModName.CommonItemTooltip.CopperCrit", 3)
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

            CopperCritEffect(player, target, damageDone);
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

            if (projectile.type == ModContent.ProjectileType<CopperLightningProjectile>())
            {
                return;
            }

            if (!hit.Crit)
                return;

            CopperCritEffect(player, target, damageDone);
        }

        private void CopperCritEffect(Player player, NPC target, int damageDone)
        {
            if (Main.myPlayer != player.whoAmI)
                return;

            int scaledDamage = damageDone / 2;

            Projectile.NewProjectile(
                player.GetSource_OnHit(target),
                target.Center - Vector2.UnitY * 40f,
                Vector2.Zero,
                ModContent.ProjectileType<CopperLightningProjectile>(),
                scaledDamage,
                0f,
                player.whoAmI,
                target.whoAmI,
                -1f,
                0f
            );

            SoundEngine.PlaySound(SoundID.Item94, player.Center);
        }
    }
}
