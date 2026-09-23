using System;
using System.IO;
using OddModName.Content.Items.VanillaArmorChanges;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Networking.Handlers
{
    public static class LeadDownslamStartHandler
    {
        public static void Handle(BinaryReader reader, int whoAmI)
        {
            Console.WriteLine(
                $"[OddModName] START packet received. whoAmI={whoAmI}, netMode={Main.netMode}"
            );

            if (Main.netMode != NetmodeID.Server)
                return;

            if (!Main.player.IndexInRange(whoAmI))
                return;

            Player player = Main.player[whoAmI];

            if (!player.active || player.dead)
                return;

            LeadArmorChange armorChange = ModContent.GetInstance<LeadArmorChange>();

            if (!armorChange.IsWearingEntireSet(player))
                return;

            Console.WriteLine($"[OddModName] START validation passed for player {whoAmI}");

            LeadPlayer leadPlayer = player.GetModPlayer<LeadPlayer>();

            leadPlayer.ServerStartDownslam();

            Console.WriteLine($"[OddModName] START state set for player {whoAmI}");
        }
    }
}
