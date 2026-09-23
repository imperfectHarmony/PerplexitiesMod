using OddModName.Common.Players;
using Terraria;
using Terraria.ModLoader;

namespace OddModName.Content.Buffs.UnstableConcoctions
{
    public class SecondWind : ModBuff
    {
        public override string Texture =>
            "OddModName/Content/Buffs/UnstableConcoctions/Positives/SecondWind/SecondWindBuff";

        private const int HealthThresholdPercent = 20;
        private const int BonusHealth = 300;
        private const int ActiveDuration = 600; // 10 seconds

        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = false;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            var mechanism = player.GetModPlayer<ConcoctionMechanismPlayer>();

            // Only apply the bonus max HP while Second Wind is active.
            if (mechanism.IsActive(Type))
                player.statLifeMax2 += BonusHealth;
        }

        public void OnPlayerHurt(Player player, Player.HurtInfo hurtInfo)
        {
            var mechanism = player.GetModPlayer<ConcoctionMechanismPlayer>();

            // Already activated, so do nothing.
            if (mechanism.IsActive(Type))
                return;

            int threshold = player.statLifeMax2 * HealthThresholdPercent / 100;

            // The hit didn't bring us low enough.
            if (player.statLife > threshold)
                return;

            // Activate Second Wind.
            if (!mechanism.StartActiveTimer(Type, ActiveDuration))
                return;

            // Give the player the bonus health immediately.
            player.statLifeMax2 += BonusHealth;
            player.statLife += BonusHealth;

            // cleanse all debuffs
            for (int i = 0; i < Player.MaxBuffs; i++)
            {
                if (player.buffType[i] <= 0)
                    continue;

                if (Main.debuff[player.buffType[i]])
                    player.DelBuff(i);
            }
        }
    }
}
