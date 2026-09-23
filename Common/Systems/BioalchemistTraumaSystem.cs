using OddModName.Common.Players;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace OddModName.Common.Systems
{
    public class BioalchemistTraumaSystem : ModSystem
    {
        public int TimesFledToEnvironment;

        public override void SaveWorldData(TagCompound tag)
        {
            if (TimesFledToEnvironment > 0)
                tag["BioEnvFlees"] = TimesFledToEnvironment;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            TimesFledToEnvironment = tag.ContainsKey("BioEnvFlees") ? tag.GetInt("BioEnvFlees") : 0;
        }

        public override void PostUpdateEverything()
        {
            // Triggers exactly at dawn (4:30 AM) every day
            if (Main.dayTime && Main.time == 1)
            {
                foreach (Player player in Main.ActivePlayers)
                {
                    BioalchemistStatsPlayer stats = player.GetModPlayer<BioalchemistStatsPlayer>();

                    if (stats.TimesFledToPlayers > 0)
                        stats.TimesFledToPlayers--;
                }

                // Environment trauma decays slightly faster (he rationalizes it)
                if (TimesFledToEnvironment > 0)
                {
                    TimesFledToEnvironment--;
                }
            }
        }
    }
}
