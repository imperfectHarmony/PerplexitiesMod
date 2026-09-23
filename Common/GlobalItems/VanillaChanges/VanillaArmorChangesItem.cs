using System.Collections.Generic;
using OddModName.Common.Configs;
using OddModName.Content.Items.VanillaArmorChanges;
using Terraria;
using Terraria.ModLoader;

namespace OddModName.Common.GlobalItems.VanillaChanges
{
    public class VanillaArmorChangesItem : GlobalItem
    {
        public override void SetDefaults(Item entity)
        {
            VanillaArmorChangeManager.ModifyItem(entity);
        }

        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            if (!ModContent.GetInstance<OddModServerConfig>().QoL.EnableArmorChanges)
                return;

            VanillaArmorChangeManager.ModifyTooltips(item, tooltips);
        }
    }
}
