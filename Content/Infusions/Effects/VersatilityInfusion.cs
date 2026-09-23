using Microsoft.Xna.Framework;
using OddModName.Common.GlobalItems;
using OddModName.Common.Players;
using Terraria;
using Terraria.ModLoader;

namespace OddModName.Content.Infusions.Effects
{
    public class VersatilityInfusion : InfusionDefinition
    {
        public override InfusionID ID => InfusionID.Versatility;

        private const float WeaponBonus = 0.05f;
        private const float EquipBonus = 0.01f;
        public override Color NameColor => Color.CornflowerBlue;

        public override void ModifyWeaponDamage(Item item, Player player, ref StatModifier damage)
        {
            damage += WeaponBonus;
        }

        public override void ModifyWeaponCrit(Item item, Player player, ref float crit)
        {
            crit += (100 * WeaponBonus);
        }

        public override void ModifyHitNPC(
            Item item,
            Player player,
            NPC target,
            ref NPC.HitModifiers modifiers
        )
        {
            modifiers.CritDamage += WeaponBonus;
            modifiers.ArmorPenetration += (100 * WeaponBonus);
        }

        public override bool CanConsumeAmmo(Item weapon, Item ammo, Player player)
        {
            return true;
        }

        public override void ModifyItemScale(Item item, Player player, ref float scale)
        {
            if (item.DamageType == DamageClass.Melee)
            {
                scale *= (1f + WeaponBonus);
            }
        }

        public override void UpdateEquip(Item item, Player player, InfusionGlobalItem infusion)
        {
            ApplyEquipmentBonuses(player);
        }

        public override void UpdateAccessory(
            Item item,
            Player player,
            InfusionGlobalItem infusion,
            bool hideVisual
        )
        {
            ApplyEquipmentBonuses(player);
        }

        private void ApplyEquipmentBonuses(Player player)
        {
            player.moveSpeed += EquipBonus;

            player.GetDamage<GenericDamageClass>() += EquipBonus;

            player.GetCritChance<GenericDamageClass>() += 100f * EquipBonus;

            player.statDefense += (int)(100 * EquipBonus);

            player.endurance += EquipBonus;

            player.jumpSpeedBoost += EquipBonus;

            player.GetAttackSpeed<GenericDamageClass>() += EquipBonus;

            //player.manaCost *= (1f - Bonus);
        }

        public override void UpdateEquipmentStats(
            Item item,
            Player player,
            InfusionGlobalItem infusion,
            InfusionPlayer modPlayer
        )
        {
            modPlayer.InfusionAmmoConservation += EquipBonus;
            modPlayer.InfusionManaReduction += EquipBonus;
            modPlayer.InfusionUseSpeed += EquipBonus;
        }
    }
}
