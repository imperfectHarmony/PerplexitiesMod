using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Networking.Packets
{
    public static class GoldRamStartFXPacket
    {
        public static void Send(Player player)
        {
            if (Main.netMode != NetmodeID.Server)
                return;

            ModPacket packet = OddModNameNetworking.CreatePacket(PacketType.GoldRamStartFX);

            packet.Write((byte)player.whoAmI);
            packet.Send();
        }
    }
}
