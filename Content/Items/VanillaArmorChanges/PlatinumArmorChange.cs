using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using OddModName.Content.Buffs.Negative;
using OddModName.Content.Projectiles.VanillaChanges;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Content.Items.VanillaArmorChanges
{
    public class PlatinumArmorChange : VanillaArmorChange
    {
        public override int? HeadPieceID => ItemID.PlatinumHelmet;
        public override int? BodyPieceID => ItemID.PlatinumChainmail;
        public override int? LegPieceID => ItemID.PlatinumGreaves;
        public override string ArmorSetName => "Platinum";

        public override void ModifyHeadPiece(Item item)
        {
            item.defense = 6;
        }

        public override void ModifyBodyPiece(Item item)
        {
            item.defense = 7;
        }

        public override void ModifyLegPiece(Item item)
        {
            item.defense = 6;
        }

        public override void ApplyArmorSetBonus(Player player)
        {
            PlatinumPlayer platPlayer = player.GetModPlayer<PlatinumPlayer>();
            platPlayer.SmiteActive = true;
        }

        public override void PostUpdate(Player player)
        {
            PlatinumPlayer platPlayer = player.GetModPlayer<PlatinumPlayer>();

            if (!platPlayer.SmiteActive)
                return;

            platPlayer.SmiteTimer++;

            if (platPlayer.SmiteTimer >= PlatinumPlayer.SmiteInterval)
            {
                platPlayer.SmiteTimer -= PlatinumPlayer.SmiteInterval;

                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    SmiteNearbyEnemies(player);
                    player.Heal(10);
                }
            }
        }

        private void SmiteNearbyEnemies(Player player)
        {
            const float radius = 1000f;
            float radiusSquared = radius * radius;

            List<NPC> candidates = new List<NPC>();

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!npc.CanBeChasedBy(player))
                    continue;

                if (Vector2.DistanceSquared(player.Center, npc.Center) > radiusSquared)
                    continue;

                candidates.Add(npc);
            }

            candidates.Sort(
                (a, b) =>
                    Vector2
                        .DistanceSquared(player.Center, a.Center)
                        .CompareTo(Vector2.DistanceSquared(player.Center, b.Center))
            );

            int amountToSmite = Math.Min(5, candidates.Count);

            for (int i = 0; i < amountToSmite; i++)
            {
                NPC npc = candidates[i];

                Vector2 spawnPosition = npc.Center - new Vector2(0f, 120f);

                Projectile.NewProjectile(
                    player.GetSource_FromThis(),
                    spawnPosition,
                    Vector2.UnitY * 20f,
                    ModContent.ProjectileType<PlatinumSmite>(),
                    50,
                    0f,
                    player.whoAmI,
                    npc.whoAmI
                );
            }
        }
    }

    public class PlatinumPlayer : ModPlayer
    {
        public bool SmiteActive;
        public float SmiteTimer;

        public const int SmiteInterval = 60 * 10;

        public override void ResetEffects()
        {
            SmiteActive = false;
        }

        public override void PostUpdate()
        {
            if (!SmiteActive)
                SmiteTimer = 0;
        }

        public override void OnHitNPCWithItem(
            Item item,
            NPC target,
            NPC.HitInfo hit,
            int damageDone
        )
        {
            if (!SmiteActive)
                return;

            if (target.HasBuff<ExposedDebuff>())
            {
                SmiteTimer += damageDone * 0.25f;
            }
        }

        public override void OnHitNPCWithProj(
            Projectile proj,
            NPC target,
            NPC.HitInfo hit,
            int damageDone
        )
        {
            if (!SmiteActive)
                return;

            if (proj.type == ModContent.ProjectileType<PlatinumSmite>())
                return;

            if (target.HasBuff<ExposedDebuff>())
            {
                SmiteTimer += damageDone * 0.25f;
            }
        }
    }
}
