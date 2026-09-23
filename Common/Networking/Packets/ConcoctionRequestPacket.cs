using Terraria.ModLoader;

namespace OddModName.Networking.Packets
{
    public static class ConcoctionRequestPacket
    {
        public static void Send(int npcWhoAmI)
        {
            ModPacket packet = OddModNameNetworking.CreatePacket(PacketType.ConcoctionRequest);

            packet.Write(npcWhoAmI);
            packet.Send();
        }
    }
}
