using OddModName.Common.Configs;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Common.GlobalItems.VanillaChanges
{
    public class VanillaItemChanges : GlobalItem
    {
        public override void SetDefaults(Item item)
        {
            var config = ModContent.GetInstance<OddModServerConfig>();

            if (!config.QoL.EnableItemChanges)
                return;

            if (item.type == ItemID.ReaverShark)
            {
                item.pick = 100;
            }
        }
    }
}
