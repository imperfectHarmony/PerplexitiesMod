using Microsoft.Xna.Framework;
using OddModName.Common.GlobalItems;
using OddModName.Common.Players;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;

namespace OddModName.Content.Infusions
{
    public abstract class InfusionDefinition
    {
        public abstract InfusionID ID { get; }

        public virtual LocalizedText DisplayName =>
            Language.GetText($"Mods.OddModName.Infusions.{ID}.DisplayName");

        public virtual LocalizedText Description =>
            Language.GetText($"Mods.OddModName.Infusions.{ID}.Description");

        public abstract Color NameColor { get; }

        public virtual bool CanApplyTo(Item item)
        {
            return true;
        }

        public virtual string GetCannotApplyReason(Item item)
        {
            return "";
        }

        public virtual void ModifyWeaponDamage(
            Item item,
            Player player,
            ref StatModifier damage
        ) { }

        public virtual float UseSpeedMultiplier(
            Item item,
            Player player,
            InfusionGlobalItem infusion
        )
        {
            return 1f;
        }

        public virtual void OnShoot(
            Item item,
            Player player,
            InfusionGlobalItem infusion,
            EntitySource_ItemUse_WithAmmo source,
            Vector2 position,
            Vector2 velocity,
            int type,
            int damage,
            float knockback
        ) { }

        public virtual void Update(Item item, Player player) { }

        public virtual void HoldItem(Item item, Player player, InfusionGlobalItem infusion) { }

        public virtual void UpdatePlayer(Item item, Player player, InfusionGlobalItem infusion) { }

        public virtual void UpdateLifeRegen(
            Item item,
            Player player,
            InfusionGlobalItem infusion
        ) { }

        public virtual void ModifyWeaponCrit(Item item, Player player, ref float crit) { }

        //public virtual void ModifyArmorPenetration(
        //Item item,
        //Player player,
        //ref float armorPenetration)
        //{
        //}

        public virtual void ModifyKnockback(
            Item item,
            Player player,
            ref StatModifier knockback
        ) { }

        public virtual void ModifyManaCost(Item item, Player player, ref float manaCost) { }

        public virtual void ModifyItemScale(Item item, Player player, ref float scale) { }

        public virtual void ModifyHitNPC(
            Item item,
            Player player,
            NPC target,
            ref NPC.HitModifiers modifiers
        ) { }

        public virtual bool CanConsumeAmmo(Item weapon, Item ammo, Player player)
        {
            return true;
        }

        public virtual bool CanUseItem(Item item, Player player, InfusionGlobalItem infusion)
        {
            return true;
        }

        public virtual void ModifyManaCost(
            Item item,
            Player player,
            ref float reduce,
            ref float mult
        ) { }

        public virtual void OnHitNPC(
            Item item,
            Player player,
            InfusionGlobalItem infusion,
            NPC target,
            NPC.HitInfo hit,
            int damageDone
        ) { }

        public virtual void OnHitProjectile(
            Projectile projectile,
            Player player,
            InfusionGlobalItem infusion,
            NPC target,
            NPC.HitInfo hit,
            int damageDone
        ) { }

        public virtual void ModifyPotionDelay(
            Item item,
            Player player,
            InfusionGlobalItem infusion,
            ref int potionDelay
        ) { }

        public virtual bool IsActive(Item item, Player player, InfusionGlobalItem infusion)
        {
            return false;
        }

        public virtual void UpdateEquip(Item item, Player player, InfusionGlobalItem infusion) { }

        public virtual void UpdateAccessory(
            Item item,
            Player player,
            InfusionGlobalItem infusion,
            bool hideVisual
        ) { }

        public virtual void UpdateEquipmentStats(
            Item item,
            Player player,
            InfusionGlobalItem infusion,
            InfusionPlayer modPlayer
        ) { }

        public virtual void UseOnNPC(
            Item item,
            Player player,
            NPC target,
            InfusionGlobalItem infusion
        ) { }

        public virtual void ProcessTriggers(
            Player player,
            Item item,
            InfusionGlobalItem infusion
        ) { }

        public virtual void ModifyNPCIncomingHit(NPC npc, ref NPC.HitModifiers modifiers) { }

        public virtual void ModifyNPCOutgoingHit(
            NPC npc,
            Player player,
            ref Player.HurtModifiers modifiers
        ) { }
    }
}
