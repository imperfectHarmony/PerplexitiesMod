using Microsoft.Xna.Framework;
using OddModName.Networking.Handlers;
using OddModName.Networking.Packets;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Content.Items.VanillaArmorChanges
{
    public class LeadArmorChange : VanillaArmorChange
    {
        public override int? HeadPieceID => ItemID.LeadHelmet;
        public override int? BodyPieceID => ItemID.LeadChainmail;
        public override int? LegPieceID => ItemID.LeadGreaves;
        public override string ArmorSetName => "Lead";

        public override void ModifyHeadPiece(Item item)
        {
            item.defense = 4;
        }

        public override void ModifyBodyPiece(Item item)
        {
            item.defense = 6;
        }

        public override void ModifyLegPiece(Item item)
        {
            item.defense = 4;
        }

        public override void ApplyArmorSetBonus(Player player)
        {
            player.noFallDmg = true;
        }

        public override void ModifyHurt(Player player, ref Player.HurtModifiers modifiers)
        {
            modifiers.Knockback *= 0.5f;

            if (player.GetModPlayer<LeadPlayer>().IsDownslamming)
            {
                modifiers.Knockback *= 0f;
                modifiers.FinalDamage *= 0.5f;
            }
        }

        public override void PostUpdate(Player player)
        {
            if (!IsWearingEntireSet(player))
                return;

            player.GetModPlayer<LeadPlayer>().UpdateDownslam();
        }
    }

    public class LeadPlayer : ModPlayer
    {
        private bool downWasPressed;
        private int downTapTimer;
        private const float downslamVelocity = 40f;
        private bool downslamming;
        private bool wasFalling;
        public bool IsDownslamming => downslamming;
        private int downslamProjectile = -1;

        public void ServerStartDownslam()
        {
            if (downslamming)
                return;

            if (Player.dead)
                return;

            if (Player.velocity.Y <= 0f)
                return;

            downslamming = true;
            wasFalling = false;
        }

        public void SetDownslamming(bool value)
        {
            downslamming = value;

            if (!value)
                wasFalling = false;
        }

        public override void PreUpdateMovement()
        {
            if (!downslamming)
                return;

            Player.maxFallSpeed = downslamVelocity;
            Player.velocity.Y = downslamVelocity;
            Player.armorEffectDrawShadow = true;
        }

        public void UpdateDownslam()
        {
            bool downPressed = Player.controlDown;
            bool downJustPressed = downPressed && !downWasPressed;

            downWasPressed = downPressed;

            if (downTapTimer > 0)
                downTapTimer--;

            if (downJustPressed)
            {
                if (downTapTimer > 0)
                {
                    StartDownslam();
                    downTapTimer = 0;
                }
                else
                {
                    downTapTimer = 15;
                }
            }
        }

        private void StartDownslam()
        {
            if (downslamming)
                return;

            if (Player.velocity.Y <= 0f)
                return;

            downslamming = true;

            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                LeadDownslamStartPacket.Send(Player);
            }

            if (Main.myPlayer == Player.whoAmI)
            {
                downslamProjectile = Projectile.NewProjectile(
                    Player.GetSource_FromThis(),
                    Player.Center,
                    Vector2.Zero,
                    ModContent.ProjectileType<LeadDownslamProjectile>(),
                    15,
                    4f,
                    Player.whoAmI
                );
            }
        }

        private void EndDownslam()
        {
            downslamming = false;
            wasFalling = false;

            if (
                downslamProjectile >= 0
                && downslamProjectile < Main.maxProjectiles
                && Main.projectile[downslamProjectile].active
            )
            {
                Main.projectile[downslamProjectile].Kill();
            }

            downslamProjectile = -1;
        }

        public override void PostUpdate()
        {
            if (!downslamming)
                return;

            if (wasFalling && Player.velocity.Y == 0f)
            {
                EndDownslam();

                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    DoDownslamDamage();
                }

                return;
            }

            if (Main.netMode == NetmodeID.MultiplayerClient && Player.velocity.Y < 0f)
            {
                EndDownslam();
                return;
            }

            wasFalling = Player.velocity.Y > 0f;
        }

        private void DoDownslamDamage()
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                const float radius = 150f;
                const int damage = 30;
                const float knockback = 9f;

                foreach (NPC npc in Main.npc)
                {
                    if (!npc.active || npc.friendly || npc.dontTakeDamage)
                        continue;

                    float distance = Vector2.Distance(Player.Center, npc.Center);

                    if (distance > radius)
                        continue;

                    npc.SimpleStrikeNPC(
                        damage,
                        npc.Center.X >= Player.Center.X ? 1 : -1,
                        false,
                        knockback
                    );
                }
            }

            if (Main.netMode == NetmodeID.SinglePlayer)
            {
                LeadDownslamImpactFXHandler.SpawnFX(Player.Bottom);
            }
            else if (Main.netMode == NetmodeID.Server)
            {
                LeadDownslamImpactFXPacket.Send(Player.Bottom);
            }
        }
    }
}
