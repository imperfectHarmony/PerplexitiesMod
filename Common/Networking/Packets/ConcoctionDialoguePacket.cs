using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace OddModName.Networking.Packets
{
    public static class ConcoctionDialoguePacket
    {
        public static void Send(Player player, string dialogueKey)
        {
            if (Main.netMode == NetmodeID.SinglePlayer)
            {
                Main.npcChatText = Language.GetTextValue(dialogueKey);

                return;
            }

            ModPacket packet = OddModNameNetworking.CreatePacket(PacketType.ConcoctionDialogue);

            packet.Write((byte)player.whoAmI);
            packet.Write(dialogueKey);

            packet.Send(toClient: player.whoAmI);
        }
    }
}
