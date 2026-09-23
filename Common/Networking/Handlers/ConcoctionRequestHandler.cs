using System.IO;
using OddModName.Content.NPCs;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Networking.Handlers
{
    public static class ConcoctionRequestHandler
    {
        public static void Handle(BinaryReader reader, int whoAmI)
        {
            int npcWhoAmI = reader.ReadInt32();

            if (Main.netMode != NetmodeID.Server)
                return;

            if (!Main.player.IndexInRange(whoAmI))
                return;

            Player player = Main.player[whoAmI];

            if (!player.active)
                return;

            if (!Main.npc.IndexInRange(npcWhoAmI))
                return;

            NPC npc = Main.npc[npcWhoAmI];

            if (!npc.active || npc.type != ModContent.NPCType<Bioalchemist>())
            {
                return;
            }

            if (!player.WithinRange(npc.Center, 100f))
                return;

            if (npc.ModNPC is not Bioalchemist bioalchemist)
                return;

            bioalchemist.GiveConcoction(player);
        }
    }
}
