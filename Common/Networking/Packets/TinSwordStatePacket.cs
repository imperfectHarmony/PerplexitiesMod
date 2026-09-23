using OddModName.Content.Items.VanillaArmorChanges;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Networking.Packets
{
    public static class TinSwordStatePacket
    {
        public static void Send(Player player)
        {
            if (Main.netMode != NetmodeID.Server)
                return;

            ModPacket packet = OddModNameNetworking.CreatePacket(PacketType.SyncTinSwords);

            packet.Write((byte)player.whoAmI);
            packet.Write((byte)player.GetModPlayer<TinPlayer>().TinSwords);

            packet.Send();
        }
    }
}
