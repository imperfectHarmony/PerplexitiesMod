using System.Collections.Generic;
using OddModName.Common.GlobalItems;
using OddModName.Content.Infusions;
using OddModName.Content.Infusions.Effects;
using Terraria;
using Terraria.ModLoader;

namespace OddModName.Common.Systems
{
    public class InfusionSystem : ModSystem
    {
        public override void PostSetupContent()
        {
            InfusionLoader.Register(new NoneInfusion());
            InfusionLoader.Register(new GritInfusion());
            InfusionLoader.Register(new VersatilityInfusion());
            InfusionLoader.Register(new ClarityInfusion());
        }

        // infusions only work on accessories, weapons, armour and tools that aren't bombs or other assorted items
        public static bool IsInfusableItem(Item item)
        {
            if (item == null || item.IsAir)
                return false;

            // Accessories
            if (item.accessory)
                return true;

            // Armour
            if (item.headSlot >= 0 || item.bodySlot >= 0 || item.legSlot >= 0)
                return true;

            // Weapons
            // Exclude ammo and consumable weapons such as grenades.
            if (item.damage > 0 && item.ammo == 0 && !item.consumable)
                return true;

            // Pickaxes and drills
            if (item.pick > 0)
                return true;

            // Axes and chainsaws
            if (item.axe > 0)
                return true;

            // Hammers and hamaxes
            if (item.hammer > 0)
                return true;

            return false;
        }

        public static bool TryApplyInfusion(Item item, InfusionID infusionID)
        {
            if (item == null || item.IsAir)
                return false;

            if (infusionID == InfusionID.None)
            {
                InfusionGlobalItem infusion = item.GetGlobalItem<InfusionGlobalItem>();

                infusion.Infusion = InfusionID.None;
                infusion.InfusionPower = 0f;
                infusion.InfusionTimer = 0;

                return true;
            }

            if (!IsInfusableItem(item))
                return false;

            InfusionDefinition definition = InfusionLoader.GetOrDefault(infusionID);

            InfusionGlobalItem itemInfusion = item.GetGlobalItem<InfusionGlobalItem>();

            if (!definition.CanApplyTo(item))
                return false;

            itemInfusion.Infusion = infusionID;
            itemInfusion.InfusionPower = 0f;
            itemInfusion.InfusionTimer = 0;

            return true;
        }

        public static IEnumerable<InfusionDefinition> GetApplicableInfusions(Item item)
        {
            if (!IsInfusableItem(item))
                yield break;

            foreach (InfusionDefinition definition in InfusionLoader.GetAll())
            {
                if (definition.ID == InfusionID.None)
                    continue;

                if (definition.CanApplyTo(item))
                    yield return definition;
            }
        }
    }
}
