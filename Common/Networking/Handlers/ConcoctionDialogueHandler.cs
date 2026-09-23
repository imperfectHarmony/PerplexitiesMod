using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.Localization;

namespace OddModName.Networking.Handlers
{
    public static class ConcoctionDialogueHandler
    {
        public static void Handle(BinaryReader reader, int whoAmI)
        {
            byte playerWhoAmI = reader.ReadByte();
            string dialogueKey = reader.ReadString();

            if (Main.netMode != NetmodeID.MultiplayerClient)
                return;

            if (playerWhoAmI != Main.myPlayer)
                return;

            Main.npcChatText = Language.GetTextValue(dialogueKey);
        }
    }
}
