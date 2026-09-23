using OddModName.Common.GlobalItems;
using OddModName.Common.Systems;
using OddModName.Content.Infusions;
using Terraria;
using Terraria.GameInput;
using Terraria.ModLoader;

namespace OddModName.Common.Players
{
    public class InfusionPlayer : ModPlayer
    {
        public int InfusionMessageCooldown;
        public int InfusionCooldown;
        public float InfusionAmmoConservation;
        public float InfusionManaReduction;
        public float InfusionUseSpeed;

        public bool IsInfusionOnCooldown()
        {
            return InfusionCooldown > 0;
        }

        public void SetInfusionCooldown(int ticks)
        {
            InfusionCooldown = ticks;
        }

        public override void ResetEffects()
        {
            if (InfusionMessageCooldown > 0)
                InfusionMessageCooldown--;

            if (InfusionCooldown > 0)
                InfusionCooldown--;

            InfusionAmmoConservation = 0f;
            InfusionManaReduction = 0f;
            InfusionUseSpeed = 0f;
        }

        public void ModifyManaCost(ref float reduce, ref float mult)
        {
            mult *= 1f - InfusionManaReduction;
        }

        public override void UpdateLifeRegen()
        {
            Item item = Player.HeldItem;

            if (item == null || item.IsAir)
                return;

            InfusionGlobalItem infusion = item.GetGlobalItem<InfusionGlobalItem>();

            if (infusion.Infusion == InfusionID.None)
                return;

            infusion.UpdateLifeRegen(Player);
        }

        public override void PostUpdateEquips()
        {
            Item item = Player.HeldItem;

            if (item == null || item.IsAir)
                return;

            InfusionGlobalItem infusion = item.GetGlobalItem<InfusionGlobalItem>();

            if (infusion.Infusion == InfusionID.None)
                return;

            infusion.UpdatePlayer(Player);

            infusion.ContributePlayerStats(item, Player);
        }

        public override void ProcessTriggers(TriggersSet triggersSet)
        {
            Item item = Player.HeldItem;

            if (item == null || item.IsAir)
                return;

            if (InfusionKeybindSystem.ClearInfuseKeybind.JustPressed)
            {
                InfusionSystem.TryApplyInfusion(item, InfusionID.None);
            }

            if (InfusionKeybindSystem.InfuseGritKeybind.JustPressed)
            {
                InfusionSystem.TryApplyInfusion(item, InfusionID.Grit);
            }
            if (InfusionKeybindSystem.InfuseVersatilityKeybind.JustPressed)
            {
                InfusionSystem.TryApplyInfusion(item, InfusionID.Versatility);
            }
            if (InfusionKeybindSystem.InfuseClarityKeybind.JustPressed)
            {
                InfusionSystem.TryApplyInfusion(item, InfusionID.Clarity);
            }

            InfusionGlobalItem infusion = item.GetGlobalItem<InfusionGlobalItem>();

            if (infusion.Infusion == InfusionID.None)
                return;

            infusion.ProcessTriggers(Player, item);
        }

        public override bool CanConsumeAmmo(Item weapon, Item ammo)
        {
            if (InfusionAmmoConservation > 0f && Main.rand.NextFloat() < InfusionAmmoConservation)
            {
                return false;
            }

            return true;
        }
    }
}
