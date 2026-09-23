using OddModName.Content.Items.Consumables.Potions;
using Terraria;
using Terraria.ModLoader;

namespace OddModName.Networking.Packets
{
    public static class ConcoctionSyncPacket
    {
        public static void Send(Player player, int inventorySlot, UnstableConcoctionPotion potion)
        {
            ModPacket packet = OddModNameNetworking.CreatePacket(PacketType.SyncConcoction);

            packet.Write((byte)player.whoAmI);
            packet.Write((byte)inventorySlot);

            potion.SendNetworkState(packet);

            packet.Send();
        }
    }
}
