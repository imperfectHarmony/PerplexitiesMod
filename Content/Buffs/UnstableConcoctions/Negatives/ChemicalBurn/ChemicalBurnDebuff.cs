using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Content.Buffs.UnstableConcoctions
{
    public class ChemicalBurnDebuff : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.CursedInferno;

        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
        }

        // Allows you to make this buff give certain effects to the given player
        public override void Update(Player player, ref int buffIndex)
        {
            player.GetModPlayer<ChemicalBurnPlayer>().ChemicalBurnDebuff = true;
            player.statDefense -= 10;
        }
    }

    public class ChemicalBurnPlayer : ModPlayer
    {
        // Flag checking when life regen debuff should be activated
        public bool ChemicalBurnDebuff;

        public override void ResetEffects()
        {
            ChemicalBurnDebuff = false;
        }

        // Allows you to give the player a negative life regeneration based on its state (for example, the "On Fire!" debuff makes the player take damage-over-time)
        // This is typically done by setting player.lifeRegen to 0 if it is positive, setting player.lifeRegenTime to 0, and subtracting a number from player.lifeRegen
        // The player will take damage at a rate of half the number you subtract per second
        public override void UpdateBadLifeRegen()
        {
            if (ChemicalBurnDebuff)
            {
                if (Player.lifeRegen > 0)
                    Player.lifeRegen /= 2;
                Player.lifeRegenTime = 0;
                // lifeRegen is measured in 1/2 life per second
                Player.lifeRegen -= 32;
            }
        }
    }
}
