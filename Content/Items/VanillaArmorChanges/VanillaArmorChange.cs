using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace OddModName.Content.Items.VanillaArmorChanges
{
    public abstract class VanillaArmorChange : ILoadable
    {
        protected Mod Mod => ModContent.GetInstance<OddModName>();

        public abstract int? HeadPieceID { get; }

        public abstract int? BodyPieceID { get; }

        public abstract int? LegPieceID { get; }

        public virtual int[] AlternativeHeadPieceIDs => new int[0];

        public virtual int[] AlternativeBodyPieceIDs => new int[0];

        public virtual int[] AlternativeLegPieceIDs => new int[0];

        public virtual string ArmorSetName => null;

        public virtual bool NeedsToCreateSetBonusTextManually => true;

        public virtual void UpdateSetBonusText(ref string setBonusText)
        {
            setBonusText = Language.GetTextValue($"Mods.OddModName.SetBonus.{ArmorSetName}");
        }

        // armor functions

        public virtual void ModifyHeadPiece(Item item) { }

        public virtual void ModifyBodyPiece(Item item) { }

        public virtual void ModifyLegPiece(Item item) { }

        public virtual void ApplyHeadPieceEffect(Player player) { }

        public virtual void ApplyBodyPieceEffect(Player player) { }

        public virtual void ApplyLegPieceEffect(Player player) { }

        public virtual void ModifyHeadPieceTooltip(Item item, List<TooltipLine> tooltips) { }

        public virtual void ModifyBodyPieceTooltip(Item item, List<TooltipLine> tooltips) { }

        public virtual void ModifyLegPieceTooltip(Item item, List<TooltipLine> tooltips) { }

        public virtual void ApplyArmorSetBonus(Player player) { }

        // broader functions
        private bool IsPieceValid(int equippedID, int? primaryID, int[] alternatives)
        {
            if (primaryID.HasValue && equippedID == primaryID.Value)
                return true;

            return alternatives.Contains(equippedID);
        }

        public bool IsWearingEntireSet(Player player)
        {
            return IsPieceValid(player.armor[0].type, HeadPieceID, AlternativeHeadPieceIDs)
                && IsPieceValid(player.armor[1].type, BodyPieceID, AlternativeBodyPieceIDs)
                && IsPieceValid(player.armor[2].type, LegPieceID, AlternativeLegPieceIDs);
        }

        public void ApplyIndividualPieceEffects(Player player)
        {
            if (IsPieceValid(player.armor[0].type, HeadPieceID, AlternativeHeadPieceIDs))
            {
                ApplyHeadPieceEffect(player);
            }

            if (IsPieceValid(player.armor[1].type, BodyPieceID, AlternativeBodyPieceIDs))
            {
                ApplyBodyPieceEffect(player);
            }

            if (IsPieceValid(player.armor[2].type, LegPieceID, AlternativeLegPieceIDs))
            {
                ApplyLegPieceEffect(player);
            }
        }

        public void ModifyTooltip(Item item, List<TooltipLine> tooltips)
        {
            if (IsPieceValid(item.type, HeadPieceID, AlternativeHeadPieceIDs))
                ModifyHeadPieceTooltip(item, tooltips);

            if (IsPieceValid(item.type, BodyPieceID, AlternativeBodyPieceIDs))
                ModifyBodyPieceTooltip(item, tooltips);

            if (IsPieceValid(item.type, LegPieceID, AlternativeLegPieceIDs))
                ModifyLegPieceTooltip(item, tooltips);
        }

        public void Load(Mod mod)
        {
            VanillaArmorChangeManager.ArmorChanges.Add(this);
        }

        public void Unload() { }

        // event access
        public virtual void OnHitNPCWithItem(
            Player player,
            Item item,
            NPC target,
            NPC.HitInfo hit,
            int damageDone
        ) { }

        public virtual void OnHitNPCWithProj(
            Player player,
            Projectile projectile,
            NPC target,
            NPC.HitInfo hit,
            int damageDone
        ) { }

        public virtual void ModifyHurt(Player player, ref Player.HurtModifiers modifiers) { }

        public virtual void PostUpdate(Player player) { }

        public virtual void OnHitByNPC(Player player, NPC npc, Player.HurtInfo hurtInfo) { }

        public virtual void OnHitByProjectile(
            Player player,
            Projectile projectile,
            Player.HurtInfo hurtInfo
        ) { }

        public virtual void PostUpdateEquips(Player player) { }
    }
}
