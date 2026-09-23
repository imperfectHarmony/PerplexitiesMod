using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Content.Buffs.UnstableConcoctions
{
    public class MetabolicCrash : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.Starving;

        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
            BuffID.Sets.LongerExpertDebuff[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.moveSpeed -= 0.5f;
            player.lifeRegen -= 20;
            player.GetDamage(DamageClass.Generic) -= 0.2f;
            // absolute misery -> player.statDefense -= 10;
        }
    }
}
