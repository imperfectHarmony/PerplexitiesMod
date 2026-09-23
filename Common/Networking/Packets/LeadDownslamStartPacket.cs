using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Networking.Packets
{
    public static class LeadDownslamStartPacket
    {
        public static void Send(Player player)
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
                return;

            Console.WriteLine($"[OddModName] Sending LeadDownslamStart for player {player.whoAmI}");

            ModPacket packet = OddModNameNetworking.CreatePacket(PacketType.LeadDownslamStart);

            packet.Send();
        }
    }
}
