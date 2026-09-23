using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Content.Buffs.UnstableConcoctions
{ // aka UnstableSwiftness
    public class AdrenalInjectionBuff : ModBuff
    {
        public override string Texture =>
            "OddModName/Content/Buffs/UnstableConcoctions/Positives/AdrenalInjection/AdrenalInjectionBuff";

        private const float MoveSpeedBonus = 0.5f;
        private const float JumpSpeedBonus = 0.4f;
        private const float AttackSpeedBonus = 0.2f;

        private const int CrashDuration = 60;

        public override void SetStaticDefaults() { }

        public override bool RightClick(int buffIndex)
        {
            Player player = Main.LocalPlayer;
            player.armorEffectDrawShadow = false;
            SoundEngine.PlaySound(SoundID.Item94);
            player.AddBuff(ModContent.BuffType<AdrenalInjectionCrash>(), CrashDuration);
            return true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.moveSpeed += MoveSpeedBonus;
            player.jumpSpeedBoost += JumpSpeedBonus;
            player.GetAttackSpeed(DamageClass.Generic) += AttackSpeedBonus;
            player.armorEffectDrawShadow = true;

            if (Main.rand.NextBool(2))
            {
                int dustType = Main.rand.NextBool() ? DustID.Electric : DustID.GreenTorch;

                Dust dust = Dust.NewDustDirect(
                    player.position,
                    player.width,
                    player.height,
                    dustType
                );

                dust.velocity *= 1.5f;
                dust.velocity -= player.velocity * 0.3f;
                dust.scale = Main.rand.NextFloat(1.2f, 1.8f);
                dust.noGravity = true;
            }

            if (Main.rand.NextBool(10))
            {
                int dustType = Main.rand.NextBool() ? DustID.Electric : DustID.GreenTorch;

                Dust dust = Dust.NewDustDirect(
                    player.position,
                    player.width,
                    player.height,
                    dustType
                );

                dust.velocity *= 2f;
                dust.scale = Main.rand.NextFloat(1.8f, 2.5f);
                dust.noGravity = true;
            }

            if (player.buffTime[buffIndex] == 1)
            {
                player.armorEffectDrawShadow = false;
                SoundEngine.PlaySound(SoundID.Item94);
                player.AddBuff(ModContent.BuffType<AdrenalInjectionCrash>(), CrashDuration);
            }
        }
    }
}
