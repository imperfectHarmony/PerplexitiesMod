using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Content.Buffs.UnstableConcoctions
{
    public class AdrenalInjectionCrash : ModBuff
    {
        public override string Texture =>
            "OddModName/Content/Buffs/UnstableConcoctions/Positives/AdrenalInjection/AdrenalInjectionCrash";

        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = false;
            Main.debuff[Type] = true;
            BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
            BuffID.Sets.LongerExpertDebuff[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.armorEffectDrawShadow = false;

            // Prevent movement while allowing normal gravity.
            //player.velocity.X = 0f;

            player.controlLeft = false;
            player.controlRight = false;
            player.controlJump = false;

            // Prevent item and tile use.
            player.controlUseItem = false;
            player.controlUseTile = false;

            // Prevent grappling.
            player.controlHook = false;
            player.RemoveAllGrapplingHooks();

            // Force the player off any mount.
            if (player.mount.Active)
                player.mount.Dismount(player);

            if (Main.dedServ)
                return;

            // Big burst when the crash begins.
            if (player.buffTime[buffIndex] == 60)
            {
                for (int i = 0; i < 25; i++)
                {
                    Dust dust = Dust.NewDustDirect(
                        player.position,
                        player.width,
                        player.height,
                        DustID.Smoke
                    );

                    dust.velocity *= 1.5f;
                    dust.velocity.Y -= 1f;
                    dust.scale = Main.rand.NextFloat(1.2f, 2.0f);
                    dust.alpha = 40;
                    dust.noGravity = false;
                }
            }

            // Lingering exhaustion particles.
            if (Main.rand.NextBool(4))
            {
                Dust dust = Dust.NewDustDirect(
                    player.position,
                    player.width,
                    player.height,
                    DustID.Smoke
                );

                dust.velocity *= 0.5f;
                dust.velocity.Y += 0.5f;
                dust.scale = Main.rand.NextFloat(1.0f, 1.6f);
                dust.alpha = 60;
                dust.noGravity = false;
            }
        }
    }
}
