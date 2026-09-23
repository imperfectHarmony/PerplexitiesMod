using System.Collections.Generic;
using Microsoft.Xna.Framework;
using OddModName.Networking.Packets;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace OddModName.Content.Items.VanillaArmorChanges
{
    public class GoldArmorChange : VanillaArmorChange
    {
        public override int? HeadPieceID => ItemID.GoldHelmet;
        public override int? BodyPieceID => ItemID.GoldChainmail;
        public override int? LegPieceID => ItemID.GoldGreaves;
        public override string ArmorSetName => "Gold";
        public override int[] AlternativeHeadPieceIDs => new int[] { ItemID.AncientGoldHelmet };

        public override void ModifyHeadPiece(Item item)
        {
            item.defense = 5;
        }

        public override void ModifyBodyPiece(Item item)
        {
            item.defense = 6;
        }

        public override void ModifyLegPiece(Item item)
        {
            item.defense = 5;
        }

        public override void ApplyHeadPieceEffect(Player player)
        {
            player.moveSpeed += 0.03f;
        }

        public override void ApplyBodyPieceEffect(Player player)
        {
            player.moveSpeed += 0.03f;
        }

        public override void ApplyLegPieceEffect(Player player)
        {
            player.moveSpeed += 0.04f;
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
                    "GoldMovementSpeed",
                    Language.GetTextValue("Mods.OddModName.CommonItemTooltip.GoldMovementSpeed", 3)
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
                    "GoldMovementSpeed",
                    Language.GetTextValue("Mods.OddModName.CommonItemTooltip.GoldMovementSpeed", 3)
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
                    "GoldMovementSpeed",
                    Language.GetTextValue("Mods.OddModName.CommonItemTooltip.GoldMovementSpeed", 4)
                )
            );
        }

        public override void ApplyArmorSetBonus(Player player)
        {
            player.GetModPlayer<GoldPlayer>().goldSpeed = true;
        }
    }

    public class GoldPlayer : ModPlayer
    {
        public bool goldSpeed;
        public const int DashRight = 2;
        public const int DashLeft = 3;

        private const int DashCooldownTime = 45;
        private const int RamDuration = 15;
        private const float DashSpeed = 10f;
        private const int RamDamage = 25;

        private int dashDir = -1;
        private int activeDashDirection;

        private int dashCooldown;
        private int ramTime;
        private int ramVisualTime;

        private readonly HashSet<int> rammedNPCs = new();

        public bool IsRammingVisually => ramVisualTime > 0;

        public void StartRamVisuals()
        {
            ramVisualTime = RamDuration;
        }

        public void ServerStartRam()
        {
            ramTime = RamDuration;
            rammedNPCs.Clear();
        }

        public override void ResetEffects()
        {
            goldSpeed = false;

            if (dashCooldown > 0)
                dashCooldown--;

            if (ramVisualTime > 0)
                ramVisualTime--;

            if (ramTime > 0)
            {
                ramTime--;

                if (ramTime == 0)
                    rammedNPCs.Clear();
            }

            if (
                Player.controlRight
                && Player.releaseRight
                && Player.doubleTapCardinalTimer[DashRight] < 15
            )
            {
                dashDir = DashRight;
            }
            else if (
                Player.controlLeft
                && Player.releaseLeft
                && Player.doubleTapCardinalTimer[DashLeft] < 15
            )
            {
                dashDir = DashLeft;
            }
            else
            {
                dashDir = -1;
            }
        }

        public override void PreUpdateMovement()
        {
            if (goldSpeed && dashDir != -1 && dashCooldown <= 0 && ramTime <= 0 && CanUseDash())
            {
                activeDashDirection = dashDir == DashRight ? 1 : -1;

                Player.velocity.X = activeDashDirection * DashSpeed;

                dashCooldown = DashCooldownTime;
                ramTime = RamDuration;
                ramVisualTime = RamDuration;

                rammedNPCs.Clear();

                if (Main.netMode == NetmodeID.MultiplayerClient)
                {
                    GoldRamStartPacket.Send(Player);
                }
            }

            if (ramTime > 0)
            {
                Player.velocity.X = activeDashDirection * DashSpeed;
                Player.noKnockback = true;
            }
        }

        public override void PostUpdateRunSpeeds()
        {
            if (!goldSpeed)
                return;

            Player.maxRunSpeed *= 1.1f;
            Player.runAcceleration *= 1.5f;
            Player.runSlowdown *= 1.25f;
        }

        public override void PostUpdate()
        {
            if (!Main.dedServ && IsRammingVisually)
            {
                SpawnDashDust();
                Player.armorEffectDrawShadow = true;
            }

            if (ramTime <= 0)
                return;

            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                DoRamDamage();
            }
        }

        private void SpawnDashDust()
        {
            if (!Main.rand.NextBool(2))
                return;

            int direction = activeDashDirection;

            if (direction == 0)
                return;

            Vector2 spawnPosition = Player.Center;

            spawnPosition.X -= direction * Player.width * 0.5f;
            spawnPosition.Y += Main.rand.NextFloat(-Player.height * 0.4f, Player.height * 0.4f);

            Vector2 velocity = -Player.velocity * 0.12f + Main.rand.NextVector2Circular(1.5f, 1.5f);

            Dust dust = Dust.NewDustPerfect(
                spawnPosition,
                DustID.GoldCoin,
                velocity,
                100,
                default,
                Main.rand.NextFloat(0.8f, 1.25f)
            );

            dust.noGravity = true;
        }

        private void DoRamDamage()
        {
            Rectangle playerHitbox = Player.Hitbox;
            playerHitbox.Inflate(8, 0);

            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (!CanRamNPC(npc))
                    continue;

                if (!playerHitbox.Intersects(npc.Hitbox))
                    continue;

                if (rammedNPCs.Contains(npc.whoAmI))
                    continue;

                rammedNPCs.Add(npc.whoAmI);

                Player.ApplyDamageToNPC(npc, RamDamage, 8f, activeDashDirection, false);

                if (Main.netMode == NetmodeID.SinglePlayer)
                {
                    SpawnRamImpact(npc);
                }
            }
        }

        private void SpawnRamImpact(NPC npc)
        {
            for (int i = 0; i < 12; i++)
            {
                Vector2 velocity = Main.rand.NextVector2Circular(4f, 4f);

                Dust dust = Dust.NewDustPerfect(
                    npc.Center,
                    DustID.GoldCoin,
                    velocity,
                    100,
                    default,
                    Main.rand.NextFloat(1f, 1.4f)
                );

                dust.noGravity = true;
            }

            SoundEngine.PlaySound(SoundID.Item14, npc.Center);
        }

        public override void ModifyHitByNPC(NPC npc, ref Player.HurtModifiers modifiers)
        {
            if (ramTime <= 0)
                return;

            modifiers.Cancel();
        }

        private bool CanRamNPC(NPC npc)
        {
            if (!npc.active)
                return false;

            if (npc.life <= 0)
                return false;

            if (npc.townNPC)
                return false;

            return true;
        }

        private bool CanUseDash()
        {
            return Player.dashType == DashID.None && !Player.setSolar && !Player.mount.Active;
        }
    }
}
