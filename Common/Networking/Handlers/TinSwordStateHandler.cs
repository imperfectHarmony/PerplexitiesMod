using System.IO;
using OddModName.Content.Items.VanillaArmorChanges;
using Terraria;
using Terraria.ID;

namespace OddModName.Networking.Handlers
{
    public static class TinSwordStateHandler
    {
        public static void Handle(BinaryReader reader, int whoAmI)
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
                return;

            int playerWhoAmI = reader.ReadByte();
            int tinSwords = reader.ReadByte();

            if (!Main.player.IndexInRange(playerWhoAmI))
                return;

            Player player = Main.player[playerWhoAmI];

            if (!player.active)
                return;

            player.GetModPlayer<TinPlayer>().TinSwords = tinSwords;
        }
    }
}
