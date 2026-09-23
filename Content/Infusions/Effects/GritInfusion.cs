using System;
using Microsoft.Xna.Framework;
using OddModName.Common.GlobalItems;
using OddModName.Common.Players;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace OddModName.Content.Infusions.Effects
{
    public class GritInfusion : InfusionDefinition
    {
        public override InfusionID ID => InfusionID.Grit;
        public override Color NameColor => Color.DarkRed;

        private const float MaxPower = 1f;
        private const float PowerPerShot = 0.05f;
        private const int HealDelay = 60;
        private const int DecayDelay = 10;

        private const float PowerDecayPerTick = MaxPower / (HealDelay - DecayDelay);

        private const float MaxHpPerSecond = 0.15f;
        private const float MaxAttackSpeedBonus = 0.50f;

        private const float MaxGritDR = 0.50f;

        private const float MaxMissingHPHealed = 0.75f;
        private const float DamageToHealingRatio = 0.05f;

        private static readonly string[] GritDeathMessages =
        {
            "Mods.OddModName.DeathReasons.Grit1",
            "Mods.OddModName.DeathReasons.Grit2",
            "Mods.OddModName.DeathReasons.Grit3",
            "Mods.OddModName.DeathReasons.Grit4",
        };

        public override bool CanApplyTo(Item item)
        {
            if (item.accessory)
                return false;

            if (item.sentry)
                return false;

            if (item.DamageType == DamageClass.Summon)
                return false;

            if (item.headSlot != -1 || item.bodySlot != -1 || item.legSlot != -1)
                return false;

            if (item.pick > 0 || item.axe > 0 || item.hammer > 0)
                return false;

            return true;
        }

        public override string GetCannotApplyReason(Item item)
        {
            return base.GetCannotApplyReason(item);
        }

        public override bool IsActive(Item item, Player player, InfusionGlobalItem infusion)
        {
            return infusion.InfusionPower > 0f || infusion.InfusionDamageDealt > 0f;
        }

        public override float UseSpeedMultiplier(
            Item item,
            Player player,
            InfusionGlobalItem infusion
        )
        {
            float speedBonus = infusion.InfusionPower * MaxAttackSpeedBonus * 2;

            return 1f + speedBonus;
        }

        public override void HoldItem(Item item, Player player, InfusionGlobalItem infusion)
        {
            var modPlayer = player.GetModPlayer<InfusionPlayer>();

            infusion.InfusionTimer++;

            if (player.itemAnimation <= 0 && infusion.InfusionTimer > DecayDelay)
            {
                infusion.InfusionPower -= PowerDecayPerTick;

                if (infusion.InfusionPower < 0f)
                    infusion.InfusionPower = 0f;
            }

            if (player.itemAnimation > 0)
            {
                float hpPerTick =
                    player.statLifeMax2 * MaxHpPerSecond * infusion.InfusionPower / 60f;

                infusion.InfusionAccumulator += hpPerTick;

                if (infusion.InfusionAccumulator >= 1f)
                {
                    int damage = (int)infusion.InfusionAccumulator;

                    infusion.InfusionAccumulator -= damage;

                    player.statLife -= damage;

                    if (player.statLife <= 0)
                    {
                        player.statLife = 0;

                        string deathMessage = Main.rand.NextFromList(GritDeathMessages);

                        player.KillMe(
                            PlayerDeathReason.ByCustomReason(
                                NetworkText.FromKey(deathMessage, player.name)
                            ),
                            1000,
                            0
                        );
                    }
                }
            }
            else
            {
                //GritDrainAccumulator = 0f;
            }

            if (infusion.InfusionTimer == HealDelay)
            {
                HealFromGrit(player, infusion);
            }
        }

        public override void OnShoot(
            Item item,
            Player player,
            InfusionGlobalItem infusion,
            EntitySource_ItemUse_WithAmmo source,
            Vector2 position,
            Vector2 velocity,
            int type,
            int damage,
            float knockback
        )
        {
            infusion.InfusionPower += PowerPerShot;

            if (infusion.InfusionPower > MaxPower)
                infusion.InfusionPower = MaxPower;

            infusion.InfusionTimer = 0;
        }

        public override void UpdatePlayer(Item item, Player player, InfusionGlobalItem infusion)
        {
            player.endurance += infusion.InfusionPower * MaxGritDR;

            player.blackBelt = false;
            player.shadowDodge = false;
            player.brainOfConfusionItem = null;
        }

        public override void UpdateLifeRegen(Item item, Player player, InfusionGlobalItem infusion)
        {
            if (player.lifeRegen > 0)
                player.lifeRegen = 0;
        }

        private void HealFromGrit(Player player, InfusionGlobalItem infusion)
        {
            if (infusion.InfusionDamageDealt <= 0f)
                return;

            int missingHP = player.statLifeMax2 - player.statLife;

            if (missingHP <= 0)
            {
                infusion.InfusionDamageDealt = 0f;
                return;
            }

            int maxHeal = (int)(missingHP * MaxMissingHPHealed);

            int healAmount = (int)(infusion.InfusionDamageDealt * DamageToHealingRatio);

            healAmount = Math.Min(healAmount, maxHeal);

            if (healAmount > 0)
            {
                player.Heal(healAmount);

                SoundEngine.PlaySound(SoundID.DD2_DarkMageHealImpact, player.Center);
            }

            infusion.InfusionDamageDealt = 0f;
            infusion.InfusionPower = 0f;
            infusion.InfusionAccumulator = 0f;
        }

        public override void OnHitNPC(
            Item item,
            Player player,
            InfusionGlobalItem infusion,
            NPC target,
            NPC.HitInfo hit,
            int damageDone
        )
        {
            if (target.immortal || target.dontTakeDamage)
                return;

            infusion.InfusionDamageDealt += damageDone;
            infusion.InfusionTimer = 0;
        }

        public override void OnHitProjectile(
            Projectile projectile,
            Player player,
            InfusionGlobalItem infusion,
            NPC target,
            NPC.HitInfo hit,
            int damageDone
        )
        {
            if (target.type == NPCID.TargetDummy || target.immortal || target.dontTakeDamage)
            {
                return;
            }

            infusion.InfusionDamageDealt += damageDone;
            infusion.InfusionTimer = 0;
        }

        //public override void ModifyPotionDelay(
        //    Item item,
        //    Player player,
        //    InfusionGlobalItem infusion,
        //    ref int potionDelay)
        //{
        //    if (player.itemAnimation > 0)
        //        potionDelay *= 2;

        //    Main.NewText($"Ayo bruh what");
        //}

        public override bool CanUseItem(Item item, Player player, InfusionGlobalItem infusion)
        {
            if (IsActive(player.HeldItem, player, infusion) && item.healLife > 0)
            {
                return false;
            }

            return true;
        }
    }
}
