using Microsoft.Xna.Framework;
using OddModName.Common.GlobalItems;
using OddModName.Common.Players;
using OddModName.Common.Systems;
using OddModName.Content.Buffs;
using Terraria;
using Terraria.ModLoader;

namespace OddModName.Content.Infusions.Effects
{
    public class ClarityInfusion : InfusionDefinition
    {
        public override InfusionID ID => InfusionID.Clarity;

        public override Color NameColor => Color.BlueViolet;

        private const float CurseRadius = 250f;
        private const int CurseDuration = 60 * 15;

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

        public override void ProcessTriggers(Player player, Item item, InfusionGlobalItem infusion)
        {
            if (!InfusionKeybindSystem.ClarityCurseKeybind.JustPressed)
                return;

            InfusionPlayer modPlayer = player.GetModPlayer<InfusionPlayer>();

            if (modPlayer.IsInfusionOnCooldown())
            {
                CombatText.NewText(player.getRect(), Color.BlueViolet, "Curse is on cooldown!");
                return;
            }

            bool cursedSomething = false;

            // Your cursor-radius NPC loop here
            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (!npc.CanBeChasedBy())
                    continue;

                float distance = Vector2.Distance(Main.MouseWorld, npc.Center);

                if (distance > CurseRadius)
                    continue;

                npc.AddBuff(ModContent.BuffType<ClarityCursed>(), CurseDuration);

                cursedSomething = true;
            }

            if (cursedSomething)
            {
                modPlayer.SetInfusionCooldown(30 * 60);
            }
        }

        public override void ModifyNPCIncomingHit(NPC npc, ref NPC.HitModifiers modifiers)
        {
            modifiers.ScalingArmorPenetration += 1f;
            modifiers.FinalDamage *= 1f / npc.takenDamageMultiplier;
        }

        public override void ModifyWeaponCrit(Item item, Player player, ref float crit)
        {
            crit = 0f;
        }

        public override void ModifyNPCOutgoingHit(
            NPC npc,
            Player player,
            ref Player.HurtModifiers modifiers
        )
        {
            modifiers.FinalDamage *= 0.5f;
        }
    }
}
