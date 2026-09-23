using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using OddModName.Content.Projectiles.VanillaChanges;
using OddModName.Networking.Packets;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace OddModName.Content.Items.VanillaArmorChanges
{
    public class TinArmorChange : VanillaArmorChange
    {
        public override int? HeadPieceID => ItemID.TinHelmet;
        public override int? BodyPieceID => ItemID.TinChainmail;
        public override int? LegPieceID => ItemID.TinGreaves;

        public override string ArmorSetName => "Tin";

        public override void ModifyHeadPiece(Item item)
        {
            item.defense = 4;
        }

        public override void ModifyBodyPiece(Item item)
        {
            item.defense = 4;
        }

        public override void ModifyLegPiece(Item item)
        {
            item.defense = 3;
        }

        public override void ApplyHeadPieceEffect(Player player)
        {
            player.endurance += 0.02f;
        }

        public override void ApplyBodyPieceEffect(Player player)
        {
            player.endurance += 0.02f;
        }

        public override void ApplyLegPieceEffect(Player player)
        {
            player.endurance += 0.01f;
        }

        public override void ModifyHeadPieceTooltip(Item item, List<TooltipLine> tooltips)
        {
            int defenseIndex = tooltips.FindIndex(x => x.Name == "Defense");

            if (defenseIndex < 0)
                return;

            tooltips.Insert(
                defenseIndex + 1,
                new TooltipLine(
                    Mod,
                    "TinDR",
                    Language.GetTextValue("Mods.OddModName.CommonItemTooltip.TinDR", 2)
                )
            );
        }

        public override void ModifyBodyPieceTooltip(Item item, List<TooltipLine> tooltips)
        {
            int defenseIndex = tooltips.FindIndex(x => x.Name == "Defense");

            if (defenseIndex < 0)
                return;

            tooltips.Insert(
                defenseIndex + 1,
                new TooltipLine(
                    Mod,
                    "TinDR",
                    Language.GetTextValue("Mods.OddModName.CommonItemTooltip.TinDR", 2)
                )
            );
        }

        public override void ModifyLegPieceTooltip(Item item, List<TooltipLine> tooltips)
        {
            int defenseIndex = tooltips.FindIndex(x => x.Name == "Defense");

            if (defenseIndex < 0)
                return;

            tooltips.Insert(
                defenseIndex + 1,
                new TooltipLine(
                    Mod,
                    "TinDR",
                    Language.GetTextValue("Mods.OddModName.CommonItemTooltip.TinDR", 1)
                )
            );
        }

        public override void PostUpdate(Player player)
        {
            TinPlayer tinPlayer = player.GetModPlayer<TinPlayer>();

            if (!IsWearingEntireSet(player))
            {
                if (tinPlayer.TinSwords > 0)
                {
                    tinPlayer.TinSwords = 0;
                    TinSwordStatePacket.Send(player);
                }
            }

            SyncSwordProjectiles(player);
        }

        public override void OnHitNPCWithItem(
            Player player,
            Item item,
            NPC target,
            NPC.HitInfo hit,
            int damageDone
        )
        {
            TryGenerateSword(player, damageDone);
        }

        public override void OnHitNPCWithProj(
            Player player,
            Projectile projectile,
            NPC target,
            NPC.HitInfo hit,
            int damageDone
        )
        {
            if (projectile.type == ModContent.ProjectileType<TinSword>())
                return;

            TryGenerateSword(player, damageDone);
        }

        public override void ModifyHurt(Player player, ref Player.HurtModifiers modifiers)
        {
            if (!IsWearingEntireSet(player))
                return;

            TinPlayer tinPlayer = player.GetModPlayer<TinPlayer>();

            if (tinPlayer.TinSwords <= 0)
                return;

            modifiers.ModifyHurtInfo += (ref Player.HurtInfo hurtInfo) =>
            {
                if (Main.netMode == NetmodeID.MultiplayerClient)
                    return;

                // eat a tin sword
                tinPlayer.TinSwords--;

                // damage halved
                hurtInfo.Damage = (int)MathF.Ceiling(hurtInfo.Damage * 0.5f);

                // if NPC hit, retaliate
                if (
                    hurtInfo.DamageSource.SourceNPCIndex is int npcIndex
                    && Main.npc.IndexInRange(npcIndex)
                )
                {
                    NPC npc = Main.npc[npcIndex];

                    if (npc.active && !npc.friendly)
                    {
                        npc.SimpleStrikeNPC(12, player.direction, false, 4f);
                    }
                }

                TinSwordStatePacket.Send(player);
                KillOneTinSword(player);
            };
        }

        private void TryGenerateSword(Player player, int damageDone)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            if (!IsWearingEntireSet(player))
                return;

            if (damageDone <= 0)
                return;

            TinPlayer tinPlayer = player.GetModPlayer<TinPlayer>();

            if (tinPlayer.TinSwords >= TinPlayer.MaxTinSwords)
                return;

            if (tinPlayer.SwordCooldown > 0)
                return;

            tinPlayer.TinSwords++;
            tinPlayer.SwordCooldown = TinPlayer.SwordCooldownTime;

            TinSwordStatePacket.Send(player);
        }

        private void SyncSwordProjectiles(Player player)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            TinPlayer tinPlayer = player.GetModPlayer<TinPlayer>();

            int swordType = ModContent.ProjectileType<TinSword>();

            bool[] slotsOccupied = new bool[TinPlayer.MaxTinSwords];

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile projectile = Main.projectile[i];

                if (
                    !projectile.active
                    || projectile.owner != player.whoAmI
                    || projectile.type != swordType
                )
                {
                    continue;
                }

                int slot = (int)projectile.ai[0];

                if (slot >= 0 && slot < TinPlayer.MaxTinSwords)
                {
                    if (slot < tinPlayer.TinSwords)
                    {
                        slotsOccupied[slot] = true;
                    }
                    else
                    {
                        // No longer supposed to exist.
                        projectile.Kill();
                    }
                }
                else
                {
                    projectile.Kill();
                }
            }

            for (int slot = 0; slot < tinPlayer.TinSwords; slot++)
            {
                if (slotsOccupied[slot])
                    continue;

                Projectile.NewProjectile(
                    player.GetSource_FromThis(),
                    player.Center,
                    Vector2.Zero,
                    swordType,
                    9,
                    10f,
                    player.whoAmI,
                    slot
                );
            }
        }

        private void KillOneTinSword(Player player)
        {
            int swordType = ModContent.ProjectileType<TinSword>();

            int swordToKill = -1;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile projectile = Main.projectile[i];

                if (
                    !projectile.active
                    || projectile.owner != player.whoAmI
                    || projectile.type != swordType
                )
                {
                    continue;
                }

                int slot = (int)projectile.ai[0];

                if (slot > swordToKill)
                    swordToKill = slot;
            }

            if (swordToKill < 0)
                return;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile projectile = Main.projectile[i];

                if (
                    !projectile.active
                    || projectile.owner != player.whoAmI
                    || projectile.type != swordType
                )
                {
                    continue;
                }

                if ((int)projectile.ai[0] == swordToKill)
                {
                    projectile.Kill();
                    return;
                }
            }
        }
    }

    public class TinPlayer : ModPlayer
    {
        public int TinSwords;

        public const int MaxTinSwords = 3;
        public const int SwordCooldownTime = 15;

        public int SwordCooldown;

        public override void PostUpdate()
        {
            if (SwordCooldown > 0)
                SwordCooldown--;
        }
    }
}
