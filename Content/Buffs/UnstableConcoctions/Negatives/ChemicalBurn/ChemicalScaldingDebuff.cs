using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Content.Buffs.UnstableConcoctions
{
    public class ChemicalScaldingDebuff : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.Poisoned;

        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
        }
    }

    public class ChemicalScaldingPlayer : ModPlayer
    {
        public override void OnHurt(Player.HurtInfo info)
        {
            if (Player.HasBuff(ModContent.BuffType<ChemicalScaldingDebuff>()))
            {
                Player.AddBuff(ModContent.BuffType<ChemicalBurnDebuff>(), 180);
            }
        }
    }
}
