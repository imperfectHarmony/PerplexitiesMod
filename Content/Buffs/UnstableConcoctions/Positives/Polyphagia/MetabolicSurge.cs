using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Content.Buffs.UnstableConcoctions
{
    public class MetabolicSurge : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.RapidHealing;

        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = false;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.lifeRegen += 60;
            player.moveSpeed += 0.10f;
        }
    }
}
