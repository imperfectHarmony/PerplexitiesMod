using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Content.Buffs
{
    public class GalvanizedBuff : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.PaladinsShield;

        public const float MaxDamageBonus = 0.20f;
        public const float MaxCritBonus = 10f;
        public const float MaxMoveSpeedBonus = 0.10f;
        public const float MaxJumpSpeedBonus = 1.5f;

        public override void Update(Player player, ref int buffIndex)
        {
            const float MaxTime = 60f * 10f;

            float progress = player.buffTime[buffIndex] / MaxTime;

            float damageBonus = MathHelper.Lerp(
                0f, // 0 seconds
                MaxDamageBonus, // 10 seconds
                progress
            );

            float critBonus = MathHelper.Lerp(
                0f, // 0 seconds
                MaxCritBonus, // 10 seconds
                progress
            );

            float moveSpeedBonus = MathHelper.Lerp(
                0f, // 0 seconds
                MaxMoveSpeedBonus, // 10 seconds
                progress
            );

            float jumpSpeedBonus = MathHelper.Lerp(0f, MaxJumpSpeedBonus, progress);

            player.GetDamage(DamageClass.Generic) += damageBonus;
            player.GetCritChance(DamageClass.Generic) += critBonus;
            player.jumpSpeedBoost += jumpSpeedBonus;
            player.moveSpeed += moveSpeedBonus;
        }
    }
}
