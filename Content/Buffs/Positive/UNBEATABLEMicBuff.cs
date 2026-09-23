using Terraria;
using Terraria.ModLoader;

namespace OddModName.Content.Buffs
{
    public class UNBEATABLEMicBuff : ModBuff
    {
        public override string Texture => "OddModName/Content/Buffs/Positive/UNBEATABLEMicBuff";

        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
            Main.debuff[Type] = false;
        }
    }
}
