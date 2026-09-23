using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.ModLoader;

namespace OddModName.Content.Items.VanillaArmorChanges
{
    public class VanillaArmorChangeManager : ModSystem
    {
        internal static List<VanillaArmorChange> ArmorChanges = [];

        public override void Unload()
        {
            ArmorChanges = null;
        }

        public static void ApplySetBonusTooltipChanges(Item checkItem, ref string setBonusText)
        {
            for (int i = 0; i < ArmorChanges.Count; i++)
            {
                VanillaArmorChange armorChange = ArmorChanges[i];

                bool isValidHeadPiece =
                    armorChange.HeadPieceID == checkItem.type
                    || armorChange.AlternativeHeadPieceIDs.Contains(checkItem.type);

                bool isValidBodyPiece =
                    armorChange.BodyPieceID == checkItem.type
                    || armorChange.AlternativeBodyPieceIDs.Contains(checkItem.type);

                bool isValidLegPiece =
                    armorChange.LegPieceID == checkItem.type
                    || armorChange.AlternativeLegPieceIDs.Contains(checkItem.type);

                if (
                    (isValidHeadPiece || isValidBodyPiece || isValidLegPiece)
                    && !armorChange.NeedsToCreateSetBonusTextManually
                )
                {
                    armorChange.UpdateSetBonusText(ref setBonusText);
                }
            }
        }

        public static void CreateTooltipManuallyAsNecessary(Player player)
        {
            for (int i = 0; i < ArmorChanges.Count; i++)
            {
                VanillaArmorChange armorChange = ArmorChanges[i];

                if (!armorChange.IsWearingEntireSet(player))
                    continue;

                if (!armorChange.NeedsToCreateSetBonusTextManually)
                    continue;

                armorChange.UpdateSetBonusText(ref player.setBonus);
                return;
            }
        }

        public static void ApplyIndividualPieceEffects(Player player)
        {
            for (int i = 0; i < ArmorChanges.Count; i++)
                ArmorChanges[i].ApplyIndividualPieceEffects(player);
        }

        public static void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            foreach (VanillaArmorChange armorChange in ArmorChanges)
                armorChange.ModifyTooltip(item, tooltips);
        }

        public static bool TryApplySetBonus(Player player)
        {
            for (int i = 0; i < ArmorChanges.Count; i++)
            {
                VanillaArmorChange armorChange = ArmorChanges[i];

                if (!armorChange.IsWearingEntireSet(player))
                    continue;

                armorChange.ApplyArmorSetBonus(player);
                armorChange.UpdateSetBonusText(ref player.setBonus);

                return true;
            }

            return false;
        }

        public static void ModifyItem(Item item)
        {
            for (int i = 0; i < ArmorChanges.Count; i++)
            {
                VanillaArmorChange armorChange = ArmorChanges[i];

                if (
                    armorChange.HeadPieceID == item.type
                    || armorChange.AlternativeHeadPieceIDs.Contains(item.type)
                )
                {
                    armorChange.ModifyHeadPiece(item);
                }

                if (
                    armorChange.BodyPieceID == item.type
                    || armorChange.AlternativeBodyPieceIDs.Contains(item.type)
                )
                {
                    armorChange.ModifyBodyPiece(item);
                }

                if (
                    armorChange.LegPieceID == item.type
                    || armorChange.AlternativeLegPieceIDs.Contains(item.type)
                )
                {
                    armorChange.ModifyLegPiece(item);
                }
            }
        }

        // dispatchers
        public static void OnHitNPCWithItem(
            Player player,
            Item item,
            NPC target,
            NPC.HitInfo hit,
            int damageDone
        )
        {
            for (int i = 0; i < ArmorChanges.Count; i++)
            {
                ArmorChanges[i].OnHitNPCWithItem(player, item, target, hit, damageDone);
            }
        }

        public static void OnHitNPCWithProj(
            Player player,
            Projectile projectile,
            NPC target,
            NPC.HitInfo hit,
            int damageDone
        )
        {
            for (int i = 0; i < ArmorChanges.Count; i++)
            {
                ArmorChanges[i].OnHitNPCWithProj(player, projectile, target, hit, damageDone);
            }
        }

        public static void ModifyHurt(Player player, ref Player.HurtModifiers modifiers)
        {
            for (int i = 0; i < ArmorChanges.Count; i++)
            {
                ArmorChanges[i].ModifyHurt(player, ref modifiers);
            }
        }

        public static void PostUpdate(Player player)
        {
            for (int i = 0; i < ArmorChanges.Count; i++)
            {
                ArmorChanges[i].PostUpdate(player);
            }
        }

        public static void OnHitByNPC(Player player, NPC npc, Player.HurtInfo hurtInfo)
        {
            for (int i = 0; i < ArmorChanges.Count; i++)
            {
                ArmorChanges[i].OnHitByNPC(player, npc, hurtInfo);
            }
        }

        public static void OnHitByProjectile(
            Player player,
            Projectile projectile,
            Player.HurtInfo hurtInfo
        )
        {
            for (int i = 0; i < ArmorChanges.Count; i++)
            {
                ArmorChanges[i].OnHitByProjectile(player, projectile, hurtInfo);
            }
        }

        public static void PostUpdateEquips(Player player)
        {
            for (int i = 0; i < ArmorChanges.Count; i++)
            {
                ArmorChanges[i].PostUpdateEquips(player);
            }
        }
    }
}
