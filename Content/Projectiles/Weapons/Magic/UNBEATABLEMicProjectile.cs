using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OddModName.Common.Configs;
using OddModName.Common.Players;
using OddModName.Common.Projectiles;
using OddModName.Content.Buffs;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Content.Projectiles
{
    public class UNBEATABLEMicProjectile : ModProjectile
    {
        private enum MicState
        {
            Flying,
            Settled,
            Recalling,
        }

        private MicState State;

        public bool IsSettled => State == MicState.Settled;

        public bool IsRecalling => State == MicState.Recalling;

        private float spinSpeed = MathHelper.PiOver2;

        private const float VelocityDamping = 0.96f;
        private const float SpinDamping = 0.96f;

        private const float MinSpinSpeed = 4f * (float)Math.PI / 60f;

        private bool pulseActive;
        private float currentPulseRadius;

        private int launchTimer;

        private const int LaunchGraceTime = 0;

        private const float PulseRadius = 85f;
        private const float DownBeatPulseRadius = 125f;

        private const float ContactKnockback = 4f;
        private const float ContactDamageMultiplier = 1f;

        private const int TileCollisionWidth = 28;
        private const int TileCollisionHeight = 28;

        private const float RecallSpeed = 18f;
        private const float RecallTurnSpeed = 0.2f;
        private const float RecallDistance = 24f;
        private const float RecallSpinSpeed = 0.5f;
        private int recallTimer;
        private const int MaxRecallTime = 60 * 3;

        private const float LightningRange = 400f;
        private const float LightningDamageMultiplier = 0.6f;

        private byte pulseCounter;
        private byte lastReceivedPulseCounter;
        private bool pulseWasDownbeat;

        public override string Texture => "OddModName/Content/Items/Weapons/Magic/UNBEATABLEMic";

        private Player Owner => Main.player[Projectile.owner];

        private OddModClientConfig Config => ModContent.GetInstance<OddModClientConfig>();

        public override void SetDefaults()
        {
            Projectile.width = 72;
            Projectile.height = 72;

            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;

            Projectile.penetrate = -1;

            Projectile.localNPCHitCooldown = 20;
            Projectile.usesLocalNPCImmunity = true;

            Projectile.tileCollide = false;

            Projectile.timeLeft = 60 * 60 * 10;
        }

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.HeldProjDoesNotUsePlayerGfxOffY[Type] = true;
        }

        public override void OnSpawn(IEntitySource source)
        {
            State = MicState.Flying;

            Projectile.spriteDirection = Projectile.velocity.X >= 0f ? 1 : -1;

            launchTimer = LaunchGraceTime;

            Projectile.rotation = Main.rand.NextFloat(MathHelper.TwoPi);

            spinSpeed *= Main.rand.NextBool() ? 1f : -1f;
        }

        public override void AI()
        {
            if (launchTimer > 0)
                launchTimer--;

            if (Projectile.owner != Main.myPlayer && pulseCounter != lastReceivedPulseCounter)
            {
                lastReceivedPulseCounter = pulseCounter;

                PulseVisuals(pulseWasDownbeat);
            }

            switch (State)
            {
                case MicState.Flying:
                    UpdateFlying();
                    break;

                case MicState.Settled:
                    UpdateSettled();
                    break;

                case MicState.Recalling:
                    UpdateRecall();
                    break;
            }

            if (State == MicState.Recalling)
            {
                Projectile.rotation += Math.Sign(spinSpeed) * RecallSpinSpeed;
            }
            else
            {
                spinSpeed *= SpinDamping;

                if (Math.Abs(spinSpeed) < MinSpinSpeed)
                {
                    spinSpeed = Math.Sign(spinSpeed) * MinSpinSpeed;
                }

                Projectile.rotation += spinSpeed;
            }
        }

        private void UpdateFlying()
        {
            if (Projectile.velocity.Length() < 0.1f)
            {
                Projectile.velocity = Vector2.Zero;

                SetState(MicState.Settled);

                return;
            }

            if (launchTimer <= 0)
            {
                MoveAndBounce();
            }
            else
            {
                Projectile.position += Projectile.velocity;
            }

            Projectile.velocity *= VelocityDamping;
        }

        private void UpdateSettled()
        {
            if (Projectile.owner != Main.myPlayer)
                return;

            UNBEATABLEBeatPlayer beatTimer = Owner.GetModPlayer<UNBEATABLEBeatPlayer>();

            if (!beatTimer.JustBeat)
                return;

            bool downbeat = beatTimer.BeatInBar == 0;

            TriggerPulse(downbeat);
        }

        private void TriggerPulse(bool downbeat)
        {
            pulseWasDownbeat = downbeat;
            pulseCounter++;

            Projectile.netUpdate = true;

            PulseVisuals(downbeat);
            PulseDamage(downbeat);

            FireLightning();
        }

        private void PulseDamage(bool downbeat)
        {
            pulseActive = true;

            currentPulseRadius = GetPulseRadius(downbeat);

            Rectangle oldHitbox = Projectile.getRect();

            Projectile.width = (int)(currentPulseRadius * 2f);

            Projectile.height = (int)(currentPulseRadius * 2f);

            Projectile.Center = oldHitbox.Center.ToVector2();

            Projectile.Damage();

            Projectile.width = 72;
            Projectile.height = 72;

            Projectile.Center = oldHitbox.Center.ToVector2();

            pulseActive = false;
            currentPulseRadius = 0f;
        }

        private void PulseVisuals(bool downbeat)
        {
            SpawnPulseDust(downbeat);

            if (Config.Weapons.UNBEATABLE.ShowBeatText && downbeat)
            {
                CombatText.NewText(Projectile.getRect(), Color.White, "BEAT!");
            }

            SoundStyle pulseSound = downbeat ? SoundID.Item92 : SoundID.Item94;

            SoundEngine.PlaySound(pulseSound with { Volume = 0.2f }, Projectile.Center);
        }

        private void MoveAndBounce()
        {
            Vector2 velocity = Projectile.velocity;

            int offsetX = (Projectile.width - TileCollisionWidth) / 2;

            int offsetY = (Projectile.height - TileCollisionHeight) / 2;

            if (velocity.X != 0f)
            {
                Vector2 nextPosition =
                    Projectile.position + new Vector2(velocity.X + offsetX, offsetY);

                if (Collision.SolidCollision(nextPosition, TileCollisionWidth, TileCollisionHeight))
                {
                    velocity.X *= -0.9f;
                }
                else
                {
                    Projectile.position.X += velocity.X;
                }
            }

            if (velocity.Y != 0f)
            {
                Vector2 nextPosition =
                    Projectile.position + new Vector2(offsetX, velocity.Y + offsetY);

                if (Collision.SolidCollision(nextPosition, TileCollisionWidth, TileCollisionHeight))
                {
                    velocity.Y *= -0.9f;
                }
                else
                {
                    Projectile.position.Y += velocity.Y;
                }
            }

            Projectile.velocity = velocity;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (!pulseActive)
            {
                modifiers.SourceDamage *= ContactDamageMultiplier;

                modifiers.Knockback *= ContactKnockback;
            }

            target.AddBuff(ModContent.BuffType<EnhancedElectrifiedDebuff>(), 600);
        }

        public override bool? CanHitNPC(NPC target)
        {
            if (!target.CanBeChasedBy(this))
                return false;

            if (!pulseActive && State == MicState.Settled)
            {
                return false;
            }

            if (!pulseActive)
                return true;

            return Vector2.DistanceSquared(Projectile.Center, target.Center)
                <= currentPulseRadius * currentPulseRadius;
        }

        private void SpawnPulseDust(bool downbeat)
        {
            int dustCount = 30;

            float radius = GetPulseRadius(downbeat);

            for (int i = 0; i < dustCount; i++)
            {
                float angle = MathHelper.TwoPi * i / dustCount;

                Vector2 direction = angle.ToRotationVector2();

                Vector2 position = Projectile.Center + direction * radius;

                Dust dust = Dust.NewDustPerfect(
                    position,
                    DustID.Electric,
                    direction * 2f,
                    100,
                    Color.DeepSkyBlue,
                    1.1f
                );

                dust.noGravity = true;
            }
        }

        private float GetPulseRadius(bool downbeat)
        {
            return downbeat ? DownBeatPulseRadius : PulseRadius;
        }

        private void UpdateRecall()
        {
            Player owner = Owner;

            if (!owner.active || owner.dead)
            {
                Projectile.Kill();
                return;
            }

            recallTimer++;

            if (recallTimer >= MaxRecallTime)
            {
                Projectile.Kill();
                return;
            }

            if (Projectile.owner == Main.myPlayer)
            {
                UNBEATABLEBeatPlayer beatTimer = owner.GetModPlayer<UNBEATABLEBeatPlayer>();

                if (beatTimer.JustBeat)
                {
                    bool downbeat = beatTimer.BeatInBar == 0;

                    TriggerPulse(downbeat);
                }
            }

            Vector2 toOwner = owner.Center - Projectile.Center;

            float distance = toOwner.Length();

            if (Projectile.owner == Main.myPlayer && distance <= RecallDistance)
            {
                Projectile.Kill();
                return;
            }

            Vector2 desiredVelocity = toOwner.SafeNormalize(Vector2.UnitX) * RecallSpeed;

            Projectile.velocity = Vector2.Lerp(
                Projectile.velocity,
                desiredVelocity,
                RecallTurnSpeed
            );

            if (Projectile.owner == Main.myPlayer && Projectile.timeLeft % 5 == 0)
            {
                Projectile.netUpdate = true;
            }
        }

        public void StartRecall()
        {
            if (Projectile.owner != Main.myPlayer)
                return;

            if (State == MicState.Recalling)
                return;

            SetState(MicState.Recalling);

            recallTimer = 0;

            Projectile.tileCollide = false;
        }

        private void SetState(MicState newState)
        {
            if (State == newState)
                return;

            State = newState;

            Projectile.netUpdate = true;
        }

        // lightning

        private NPC FindLightningTarget()
        {
            NPC closest = null;

            float closestDistance = LightningRange;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!npc.active || !npc.CanBeChasedBy(this))
                {
                    continue;
                }

                float distance = Vector2.Distance(Projectile.Center, npc.Center);

                if (distance >= closestDistance)
                    continue;

                closest = npc;
                closestDistance = distance;
            }

            return closest;
        }

        private void FireLightning()
        {
            if (Projectile.owner != Main.myPlayer)
                return;

            NPC target = FindLightningTarget();

            if (target == null)
                return;

            SoundEngine.PlaySound(SoundID.Item72, Projectile.Center);

            Projectile.NewProjectile(
                Projectile.GetSource_FromThis(),
                Projectile.Center,
                Vector2.Zero,
                ModContent.ProjectileType<UNBEATABLELightningProjectile>(),
                (int)(Projectile.damage * LightningDamageMultiplier),
                0f,
                Projectile.owner,
                target.whoAmI
            );
        }

        // networking

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write((byte)State);
            writer.Write(pulseCounter);
            writer.Write(pulseWasDownbeat);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            State = (MicState)reader.ReadByte();

            pulseCounter = reader.ReadByte();

            pulseWasDownbeat = reader.ReadBoolean();
        }

        // drawing

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = Terraria.GameContent.TextureAssets.Projectile[Type].Value;

            Color color = lightColor;

            if (Projectile.owner == Main.myPlayer)
            {
                color = Color.White;
            }
            else
            {
                color *= 0.55f;
            }

            if (IsRecalling)
            {
                color *= 0.5f;

                color = Color.Lerp(color, Color.DeepSkyBlue, 0.25f);
            }

            Main.EntitySpriteDraw(
                texture,
                Projectile.Center - Main.screenPosition,
                null,
                color,
                Projectile.rotation,
                texture.Size() / 2f,
                Projectile.scale,
                Projectile.spriteDirection == -1
                    ? SpriteEffects.FlipHorizontally
                    : SpriteEffects.None,
                0f
            );

            return false;
        }
    }
}
