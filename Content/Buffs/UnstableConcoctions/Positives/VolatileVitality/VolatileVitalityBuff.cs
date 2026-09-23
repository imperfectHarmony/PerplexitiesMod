using Microsoft.Xna.Framework;
using OddModName.Common.Interfaces;
using OddModName.Content.Projectiles;
using Terraria;
using Terraria.ModLoader;

namespace OddModName.Content.Buffs.UnstableConcoctions
{
    public class VolatileVitality : ModBuff, IPlayerHurtReaction
    {
        public override string Texture =>
            "OddModName/Content/Buffs/UnstableConcoctions/Positives/VolatileVitality/VolatileVitalityBuff";

        private const int CooldownDuration = 60;

        private static readonly string[] DeathMessages =
        {
            "Mods.OddModName.DeathReasons.VolatileVitality1",
            "Mods.OddModName.DeathReasons.VolatileVitality2",
            "Mods.OddModName.DeathReasons.VolatileVitality3",
            "Mods.OddModName.DeathReasons.VolatileVitality4",
        };

        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = false;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.lifeRegen += 10;
        }

        public void OnPlayerHurt(Player player, Player.HurtInfo hurtInfo)
        {
            VolatileVitalityPlayer modPlayer = player.GetModPlayer<VolatileVitalityPlayer>();

            if (modPlayer.ExplosionCooldown > 0)
                return;

            modPlayer.ExplosionCooldown = CooldownDuration;

            Projectile.NewProjectile(
                player.GetSource_Misc("VolatileVitality"),
                player.Center,
                Vector2.Zero,
                ModContent.ProjectileType<VolatileVitalityExplosion>(),
                100,
                8f,
                player.whoAmI
            );
        }

        public class VolatileVitalityPlayer : ModPlayer
        {
            public int ExplosionCooldown;
            public bool VolatileExplosionDamage;

            public override void PostUpdate()
            {
                if (ExplosionCooldown > 0)
                    ExplosionCooldown--;
            }

            public override void ModifyHurt(ref Player.HurtModifiers modifiers)
            {
                if (!VolatileExplosionDamage)
                    return;

                // Ignore 50% of the player's defense.
                modifiers.ArmorPenetration += Player.statDefense * 0.75f;

                VolatileExplosionDamage = false;
            }
        }
    }
}
