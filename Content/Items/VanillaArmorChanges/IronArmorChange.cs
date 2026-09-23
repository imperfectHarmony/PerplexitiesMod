using System;
using System.Collections.Generic;
using OddModName.Content.Buffs;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace OddModName.Content.Items.VanillaArmorChanges
{
    public class IronArmorChange : VanillaArmorChange
    {
        public override int? HeadPieceID => ItemID.IronHelmet;
        public override int? BodyPieceID => ItemID.IronChainmail;
        public override int? LegPieceID => ItemID.IronGreaves;
        public override string ArmorSetName => "Iron";
        public override int[] AlternativeHeadPieceIDs => new int[] { ItemID.AncientIronHelmet };

        // consts we need
        public const int GalvanizedMaxTime = 60 * 10;

        public const int GalvanizedTimePerHit = 60 * 1;

        public override void ModifyHeadPiece(Item item)
        {
            item.defense = 3;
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
            player.GetAttackSpeed(DamageClass.Generic) += 0.04f;
        }

        public override void ApplyBodyPieceEffect(Player player)
        {
            player.GetAttackSpeed(DamageClass.Generic) += 0.04f;
        }

        public override void ApplyLegPieceEffect(Player player)
        {
            player.GetAttackSpeed(DamageClass.Generic) += 0.04f;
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
                    "IronAttackSpeed",
                    Language.GetTextValue("Mods.OddModName.CommonItemTooltip.IronAttackSpeed", 4)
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
                    "IronAttackSpeed",
                    Language.GetTextValue("Mods.OddModName.CommonItemTooltip.IronAttackSpeed", 4)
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
                    "IronAttackSpeed",
                    Language.GetTextValue("Mods.OddModName.CommonItemTooltip.IronAttackSpeed", 4)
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

            RefreshGalvanized(player);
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

            RefreshGalvanized(player);
        }

        public void RefreshGalvanized(Player player)
        {
            int buffType = ModContent.BuffType<GalvanizedBuff>();
            int buffIndex = player.FindBuffIndex(buffType);
            bool Galvanized = player.HasBuff(ModContent.BuffType<GalvanizedBuff>());

            if (buffIndex == -1)
            {
                player.AddBuff(buffType, GalvanizedMaxTime);
                return;
            }

            player.buffTime[buffIndex] = Math.Min(
                GalvanizedMaxTime,
                player.buffTime[buffIndex] + GalvanizedTimePerHit
            );
        }
    }
}
