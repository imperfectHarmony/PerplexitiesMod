using OddModName.Content.NPCs;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace OddModName.Common.Players
{
    public class BioalchemistStatsPlayer : ModPlayer
    {
        // -1 means the player has never received a concoction.
        public int LastConcoctionDay = -1;

        public int TimesFledToPlayers = 0;

        public string creditId =>
            ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[ModContent.NPCType<Bioalchemist>()];

        public int timesFled => Main.BestiaryTracker.Kills.GetKillCount(creditId);

        public override void SaveData(TagCompound tag)
        {
            if (LastConcoctionDay >= 0)
            {
                tag["LastConcoctionDay"] = LastConcoctionDay;
            }
            tag["BioPlayerFlees"] = TimesFledToPlayers;
        }

        public override void LoadData(TagCompound tag)
        {
            LastConcoctionDay = tag.ContainsKey("LastConcoctionDay")
                ? tag.GetInt("LastConcoctionDay")
                : -1;
            TimesFledToPlayers = tag.ContainsKey("BioPlayerFlees")
                ? tag.GetInt("BioPlayerFlees")
                : 0;
        }
    }
}
