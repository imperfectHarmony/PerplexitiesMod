using Microsoft.Xna.Framework;
using OddModName.Content.Buffs;
using OddModName.Content.Projectiles;
using Terraria;
using Terraria.ModLoader;

namespace OddModName.Common.Players
{
    public class UNBEATABLEBeatPlayer : ModPlayer
    {
        public const float BPM = 170f;

        public const float TicksPerBeat = 60f * 60f / BPM;

        private float beatTimer;

        public int Beat { get; private set; }

        public int BeatInBar => Beat % 4;

        public bool JustBeat { get; private set; }

        public float BeatProgress => beatTimer / TicksPerBeat;

        public override void PostUpdate()
        {
            JustBeat = false;

            beatTimer += 1f;

            if (beatTimer >= TicksPerBeat)
            {
                beatTimer -= TicksPerBeat;
                Beat++;
                JustBeat = true;
            }
        }

        public override void PostUpdateEquips()
        {
            int nearbyMics = 0;

            int micType = ModContent.ProjectileType<UNBEATABLEMicProjectile>();

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile projectile = Main.projectile[i];

                if (!projectile.active)
                    continue;

                if (projectile.owner != Player.whoAmI)
                    continue;

                if (projectile.type != micType)
                    continue;

                if (projectile.ModProjectile is not UNBEATABLEMicProjectile mic)
                    continue;

                if (!mic.IsSettled)
                    continue;

                if (Vector2.DistanceSquared(Player.Center, projectile.Center) > 500f * 500f)
                {
                    continue;
                }

                nearbyMics++;
            }

            if (nearbyMics <= 0)
                return;

            Player.AddBuff(ModContent.BuffType<UNBEATABLEMicBuff>(), 2);

            switch (nearbyMics)
            {
                case 1:
                    Player.GetDamage(DamageClass.Magic) += 0.08f;
                    Player.GetCritChance(DamageClass.Magic) += 4f;
                    break;

                case 2:
                    Player.GetDamage(DamageClass.Magic) += 0.16f;
                    Player.GetCritChance(DamageClass.Magic) += 8f;
                    break;

                default:
                    Player.GetDamage(DamageClass.Magic) += 0.24f;
                    Player.GetCritChance(DamageClass.Magic) += 12f;
                    break;
            }
        }
    }
}
