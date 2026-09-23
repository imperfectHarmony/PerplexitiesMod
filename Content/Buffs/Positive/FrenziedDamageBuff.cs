using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace OddModName.Content.Buffs
{
    public class FrenziedDamageBuff : ModBuff
    {
        public override string Texture => "OddModName/Content/Buffs/Positive/FrenziedDamageBuff";

        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
        }

        public override bool PreDraw(
            SpriteBatch spriteBatch,
            int buffIndex,
            ref BuffDrawParams drawParams
        )
        {
            return base.PreDraw(spriteBatch, buffIndex, ref drawParams);
        }

        public override void ModifyBuffText(ref string buffName, ref string tip, ref int rare)
        {
            buffName = "Frenzied";
            tip = "Overflowing with the thrill of combat";
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.GetDamage(DamageClass.Melee) += 1.5f;
            player.moveSpeed += 0.15f;
            player.GetAttackSpeed(DamageClass.Melee) += 0.3f;
        }
    }
}
