using System.IO;
using OddModName.Content.Items.Consumables.Potions;
using Terraria;
using Terraria.ID;

namespace OddModName.Networking.Handlers
{
    public static class ConcoctionSyncHandler
    {
        public static void Handle(BinaryReader reader, int whoAmI)
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
                return;

            int playerWhoAmI = reader.ReadByte();
            int inventorySlot = reader.ReadByte();

            if (!Main.player.IndexInRange(playerWhoAmI))
                return;

            Player player = Main.player[playerWhoAmI];

            if (!player.active)
                return;

            if (inventorySlot < 0 || inventorySlot >= player.inventory.Length)
            {
                return;
            }

            Item item = player.inventory[inventorySlot];

            if (item.IsAir)
                return;

            if (item.ModItem is not UnstableConcoctionPotion potion)
                return;

            potion.ReceiveNetworkState(reader);
        }
    }
}
