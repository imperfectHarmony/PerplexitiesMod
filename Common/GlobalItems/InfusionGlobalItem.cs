using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using OddModName.Common.Players;
using OddModName.Common.Systems;
using OddModName.Content.Infusions;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace OddModName.Common.GlobalItems
{
    public class InfusionGlobalItem : GlobalItem
    {
        public InfusionID Infusion = InfusionID.None;

        public override bool InstancePerEntity => true;

        private InfusionDefinition Definition => InfusionLoader.GetOrDefault(Infusion);

        public float InfusionPower;
        public int InfusionTimer;
        public float InfusionDamageDealt;
        public float InfusionAccumulator;

        public override void ModifyWeaponDamage(Item item, Player player, ref StatModifier damage)
        {
            Definition.ModifyWeaponDamage(item, player, ref damage);
        }

        public override float UseSpeedMultiplier(Item item, Player player)
        {
            float multiplier = Definition.UseSpeedMultiplier(item, player, this);

            InfusionPlayer modPlayer = player.GetModPlayer<InfusionPlayer>();

            multiplier *= 1f + modPlayer.InfusionUseSpeed;

            return multiplier;
        }

        public override bool Shoot(
            Item item,
            Player player,
            EntitySource_ItemUse_WithAmmo source,
            Vector2 position,
            Vector2 velocity,
            int type,
            int damage,
            float knockback
        )
        {
            Definition.OnShoot(
                item,
                player,
                this,
                source,
                position,
                velocity,
                type,
                damage,
                knockback
            );

            return true;
        }

        public override void HoldItem(Item item, Player player)
        {
            if (Infusion == InfusionID.None)
                return;

            Definition.HoldItem(item, player, this);
        }

        public override void SaveData(Item item, TagCompound tag)
        {
            if (Infusion != InfusionID.None)
                tag["Infusion"] = (int)Infusion;
        }

        public override void LoadData(Item item, TagCompound tag)
        {
            Infusion = (InfusionID)tag.GetInt("Infusion");
        }

        //public override void UpdateInventory(
        //Item item,
        //Player player)
        //{
        //    Definition.Update(item, player);
        //}

        // temp test
        public override void UpdateInventory(Item item, Player player)
        {
            if (Infusion == InfusionID.None)
                return;

            Definition.Update(item, player);
        }

        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            if (!InfusionSystem.IsInfusableItem(item))
                return;

            InfusionDefinition definition = Definition;

            TooltipLine nameLine = new TooltipLine(
                Mod,
                "InfusionName",
                definition.DisplayName.Value
            );

            nameLine.OverrideColor = definition.NameColor;

            tooltips.Add(nameLine);

            TooltipLine descriptionLine = new TooltipLine(
                Mod,
                "InfusionDescription",
                definition.Description.Value
            );

            descriptionLine.OverrideColor = Color.LightGray;

            tooltips.Add(descriptionLine);
        }

        public void UpdatePlayer(Player player)
        {
            if (Infusion == InfusionID.None)
                return;

            Definition.UpdatePlayer(player.HeldItem, player, this);
        }

        public void UpdateLifeRegen(Player player)
        {
            if (Infusion == InfusionID.None)
                return;

            Definition.UpdateLifeRegen(player.HeldItem, player, this);
        }

        public override void ModifyWeaponCrit(Item item, Player player, ref float crit)
        {
            Definition.ModifyWeaponCrit(item, player, ref crit);
        }

        //public override void ModifyArmorPenetration(
        //Item item,
        //Player player,
        //ref float armorPenetration)
        //{
        //    Definition.ModifyArmorPenetration(
        //        item,
        //        player,
        //        ref armorPenetration);
        //}

        public override void ModifyHitNPC(
            Item item,
            Player player,
            NPC target,
            ref NPC.HitModifiers modifiers
        )
        {
            Definition.ModifyHitNPC(item, player, target, ref modifiers);
        }

        public override bool CanConsumeAmmo(Item weapon, Item ammo, Player player)
        {
            return Definition.CanConsumeAmmo(weapon, ammo, player);
        }

        public override void ModifyManaCost(
            Item item,
            Player player,
            ref float reduce,
            ref float mult
        )
        {
            Definition.ModifyManaCost(item, player, ref reduce, ref mult);

            player.GetModPlayer<InfusionPlayer>().ModifyManaCost(ref reduce, ref mult);
        }

        public override void ModifyItemScale(Item item, Player player, ref float scale)
        {
            Definition.ModifyItemScale(item, player, ref scale);
        }

        public override void OnHitNPC(
            Item item,
            Player player,
            NPC target,
            NPC.HitInfo hit,
            int damageDone
        )
        {
            Definition.OnHitNPC(item, player, this, target, hit, damageDone);
        }

        // misc forwarder
        public void ModifyPotionDelay(Player player, ref int potionDelay)
        {
            if (Infusion == InfusionID.None)
                return;

            Definition.ModifyPotionDelay(player.HeldItem, player, this, ref potionDelay);
        }

        // tmodloader hook
        public override void ModifyPotionDelay(Item item, Player player, ref int baseDelay)
        {
            Item heldItem = player.HeldItem;

            if (heldItem == null || heldItem.IsAir)
                return;

            InfusionGlobalItem infusion = heldItem.GetGlobalItem<InfusionGlobalItem>();

            infusion.ModifyPotionDelay(player, ref baseDelay);
        }

        // forwarder
        // misc forwarder
        public bool CanInfusionUseItem(Item item, Player player)
        {
            if (Infusion == InfusionID.None)
                return true;

            return Definition.CanUseItem(item, player, this);
        }

        // tmodloader hook
        public override bool CanUseItem(Item item, Player player)
        {
            Item heldItem = player.HeldItem;

            if (heldItem == null || heldItem.IsAir)
                return true;

            InfusionGlobalItem infusion = heldItem.GetGlobalItem<InfusionGlobalItem>();

            return infusion.CanInfusionUseItem(item, player);
        }

        public bool IsActive(Player player)
        {
            if (Infusion == InfusionID.None)
                return false;

            return Definition.IsActive(player.HeldItem, player, this);
        }

        public override void UpdateEquip(Item item, Player player)
        {
            Definition?.UpdateEquip(item, player, this);

            ContributePlayerStats(item, player);
        }

        public override void UpdateAccessory(Item item, Player player, bool hideVisual)
        {
            Definition?.UpdateAccessory(item, player, this, hideVisual);

            ContributePlayerStats(item, player);
        }

        public void ContributePlayerStats(Item item, Player player)
        {
            if (Infusion == InfusionID.None)
                return;

            InfusionDefinition definition = Definition;

            definition.UpdateEquipmentStats(
                item,
                player,
                this,
                player.GetModPlayer<InfusionPlayer>()
            );
        }

        public void UseOnNPC(Item item, Player player, NPC target)
        {
            if (Infusion == InfusionID.None)
                return;

            Definition.UseOnNPC(item, player, target, this);
        }

        public void ProcessTriggers(Player player, Item item)
        {
            if (Infusion == InfusionID.None)
                return;

            Definition.ProcessTriggers(player, item, this);
        }

        public override void NetSend(Item item, BinaryWriter writer)
        {
            writer.Write((byte)Infusion);
        }

        public override void NetReceive(Item item, BinaryReader reader)
        {
            Infusion = (InfusionID)reader.ReadByte();
        }
    }
}
