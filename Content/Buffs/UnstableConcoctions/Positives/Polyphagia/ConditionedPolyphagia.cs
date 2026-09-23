using OddModName.Common.Players;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Content.Buffs.UnstableConcoctions
{
    // aka UnstableWellFed
    public class ConditionedPolyphagia : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.WellFed3;

        private const int SurgeInterval = 60 * 5;
        private const int SurgeDuration = 60;
        private const int CrashDuration = 60 * 10;

        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = false;
            BuffID.Sets.IsWellFed[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            // ==========================================
            // CONDITIONED POLYPHAGIA
            // ==========================================

            player.statDefense += 10;
            player.GetDamage(DamageClass.Generic) += 0.15f;
            player.moveSpeed += 0.5f;
            player.GetCritChance(DamageClass.Generic) += 5;
            player.GetAttackSpeed(DamageClass.Melee) += 0.15f;
            player.GetKnockback(DamageClass.Summon) += 0.1f;
            player.pickSpeed -= 0.2f;

            // ==========================================
            // METABOLIC SURGE
            // ==========================================

            ConcoctionMechanismPlayer timerPlayer =
                player.GetModPlayer<ConcoctionMechanismPlayer>();

            if (timerPlayer.Every(Type, SurgeInterval))
            {
                player.AddBuff(ModContent.BuffType<MetabolicSurge>(), SurgeDuration);
            }

            // ==========================================
            // METABOLIC CRASH
            // ==========================================

            if (player.buffTime[buffIndex] == 1)
            {
                player.AddBuff(ModContent.BuffType<MetabolicCrash>(), CrashDuration);
            }
        }
    }
}
