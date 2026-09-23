using System;
using System.IO;
using OddModName.Content.Items.VanillaArmorChanges;
using OddModName.Networking.Packets;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Networking.Handlers
{
    public static class GoldRamStartHandler
    {
        public static void Handle(BinaryReader reader, int whoAmI)
        {
            Console.WriteLine(
                $"[OddModName] GoldRamStart received. whoAmI={whoAmI}, netMode={Main.netMode}"
            );

            if (Main.netMode != NetmodeID.Server)
                return;

            if (!Main.player.IndexInRange(whoAmI))
                return;

            Player player = Main.player[whoAmI];

            if (!player.active || player.dead)
                return;

            GoldArmorChange armorChange = ModContent.GetInstance<GoldArmorChange>();

            if (!armorChange.IsWearingEntireSet(player))
                return;

            GoldPlayer goldPlayer = player.GetModPlayer<GoldPlayer>();

            goldPlayer.ServerStartRam();

            GoldRamStartFXPacket.Send(player);
        }
    }
}
