using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Content.Buffs.UnstableConcoctions
{
    // aka UnstableIronskin
    public class FortifiedCarapaceBuff : ModBuff
    {
        public override string Texture =>
            "OddModName/Content/Buffs/UnstableConcoctions/Positives/FortifiedCarapace/FortifiedCarapaceBuff";

        public override void Update(Player player, ref int buffIndex)
        {
            // defnesive benefits
            player.statDefense += 25;
            player.noKnockback = true;

            // defensive immunities
            player.buffImmune[BuffID.Bleeding] = true;
            player.buffImmune[BuffID.BrokenArmor] = true;
            player.buffImmune[BuffID.Burning] = true;
            player.buffImmune[BuffID.Chilled] = true;
            player.buffImmune[BuffID.Confused] = true;
            player.buffImmune[BuffID.Cursed] = true;
            player.buffImmune[BuffID.Darkness] = true;
            player.buffImmune[BuffID.Poisoned] = true;
            player.buffImmune[BuffID.Silenced] = true;
            player.buffImmune[BuffID.Slow] = true;
            player.buffImmune[BuffID.Stoned] = true;
            player.buffImmune[BuffID.Weak] = true;

            // very slow
            player.moveSpeed -= 0.25f;
            player.gravity *= 1.5f;
        }
    }
}
