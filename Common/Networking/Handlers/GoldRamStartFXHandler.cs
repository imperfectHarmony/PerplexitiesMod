using System.IO;
using OddModName.Content.Items.VanillaArmorChanges;
using Terraria;
using Terraria.ID;

namespace OddModName.Networking.Handlers
{
    public static class GoldRamStartFXHandler
    {
        public static void Handle(BinaryReader reader, int whoAmI)
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
                return;

            byte playerWhoAmI = reader.ReadByte();

            if (!Main.player.IndexInRange(playerWhoAmI))
                return;

            Player player = Main.player[playerWhoAmI];

            if (!player.active)
                return;

            GoldPlayer goldPlayer = player.GetModPlayer<GoldPlayer>();

            goldPlayer.StartRamVisuals();
        }
    }
}
