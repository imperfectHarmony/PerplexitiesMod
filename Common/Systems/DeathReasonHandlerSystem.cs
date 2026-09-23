using OddModName.Content.Buffs.UnstableConcoctions;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;

namespace OddModName.Common
{
    public class DeathReasonHandlerSystem : ModSystem
    {
        public override void Load()
        {
            On_Player.KillMe += OnKillMe;
        }

        public override void Unload()
        {
            On_Player.KillMe -= OnKillMe;
        }

        private void OnKillMe(
            On_Player.orig_KillMe orig,
            Player self,
            PlayerDeathReason damageSource,
            double dmg,
            int hitDirection,
            bool pvp = false
        )
        {
            if (self.GetModPlayer<ChemicalBurnPlayer>().ChemicalBurnDebuff)
            {
                string[] ChemicalBurnDeathMessages =
                {
                    "Mods.OddModName.DeathReasons.ChemicalBurn1",
                    "Mods.OddModName.DeathReasons.ChemicalBurn2",
                    "Mods.OddModName.DeathReasons.ChemicalBurn3",
                    "Mods.OddModName.DeathReasons.ChemicalBurn4",
                };

                string deathMessage = Main.rand.NextFromList(ChemicalBurnDeathMessages);

                damageSource = PlayerDeathReason.ByCustomReason(
                    NetworkText.FromKey(deathMessage, self.name)
                );
            }

            orig(self, damageSource, dmg, hitDirection, pvp);
        }
    }
}
