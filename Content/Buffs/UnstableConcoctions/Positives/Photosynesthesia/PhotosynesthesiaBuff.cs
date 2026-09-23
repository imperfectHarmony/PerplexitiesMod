using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Content.Buffs.UnstableConcoctions
{
    public class PhotosynesthesiaBuff : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.Warmth;

        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = false;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.AddBuff(BuffID.Shine, 2);
            player.AddBuff(BuffID.NightOwl, 2);

            if (Main.eclipse)
            {
                player.GetDamage(DamageClass.Generic) += 0.10f;
                player.GetCritChance(DamageClass.Generic) += 10;
                player.lifeRegen -= 2;
                return;
            }

            if (!Main.dayTime)
            {
                // Night
                player.manaRegen += 2;
                return;
            }

            switch (GetTimeOfDay())
            {
                case 0:
                    // Dawn
                    player.lifeRegen += 2;
                    break;

                case 1:
                    // Morning
                    player.moveSpeed += 0.05f;
                    break;

                case 2:
                    // Noon
                    player.GetDamage(DamageClass.Generic) += 0.05f;
                    break;

                case 3:
                    // Afternoon
                    player.statDefense += 5;
                    break;

                case 4:
                    // Dusk
                    player.GetCritChance(DamageClass.Generic) += 5;
                    break;
            }
        }

        private static int GetTimeOfDay()
        {
            double time = Main.time;

            // Terraria's daytime lasts 54000 ticks.
            // Divide it into five roughly equal sections.

            if (time < 10800)
                return 0; // Dawn

            if (time < 21600)
                return 1; // Morning

            if (time < 32400)
                return 2; // Noon

            if (time < 43200)
                return 3; // Afternoon

            return 4; // Dusk
        }
    }
}
