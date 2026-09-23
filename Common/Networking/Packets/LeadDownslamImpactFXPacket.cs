using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Networking.Packets
{
    public static class LeadDownslamImpactFXPacket
    {
        public static void Send(Vector2 position)
        {
            if (Main.netMode != NetmodeID.Server)
                return;

            ModPacket packet = OddModNameNetworking.CreatePacket(PacketType.LeadDownslamImpactFX);

            packet.Write(position.X);
            packet.Write(position.Y);

            packet.Send();
        }
    }
}
