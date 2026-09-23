using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Content.Items.VanillaArmorChanges
{
    public class TungstenArmorChange : VanillaArmorChange
    {
        public override int? HeadPieceID => ItemID.TungstenHelmet;
        public override int? BodyPieceID => ItemID.TungstenChainmail;
        public override int? LegPieceID => ItemID.TungstenGreaves;
        public override string ArmorSetName => "Tungsten";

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
            item.defense = 4;
        }

        public override void ApplyArmorSetBonus(Player player)
        {
            player.noKnockback = true;
            player.lifeRegen += 2;
        }

        public override void PostUpdateEquips(Player player)
        {
            TungstenPlayer tungstenPlayer = player.GetModPlayer<TungstenPlayer>();

            if (!IsWearingEntireSet(player))
            {
                tungstenPlayer.TungstenBaseDefense = 0;
                tungstenPlayer.TungstenTemporaryDefense = 0;
                tungstenPlayer.TungstenRebuildCooldown = 0;
                return;
            }

            tungstenPlayer.TungstenBaseDefense = player.statDefense;

            player.statDefense += (int)tungstenPlayer.TungstenTemporaryDefense;
        }

        public override void OnHitByNPC(Player player, NPC npc, Player.HurtInfo hurtInfo)
        {
            RemoveTemporaryDefense(player, hurtInfo.Damage);
        }

        public override void OnHitByProjectile(
            Player player,
            Projectile projectile,
            Player.HurtInfo hurtInfo
        )
        {
            RemoveTemporaryDefense(player, hurtInfo.Damage);
        }

        private void RemoveTemporaryDefense(Player player, int damage)
        {
            if (!IsWearingEntireSet(player))
                return;

            TungstenPlayer tungstenPlayer = player.GetModPlayer<TungstenPlayer>();

            tungstenPlayer.TungstenTemporaryDefense -= damage * 0.33f;

            if (tungstenPlayer.TungstenTemporaryDefense < 0f)
                tungstenPlayer.TungstenTemporaryDefense = 0f;

            tungstenPlayer.TungstenRebuildCooldown = 60;
        }
    }

    public class TungstenPlayer : ModPlayer
    {
        public float TungstenBaseDefense;
        public float TungstenTemporaryDefense;
        public int TungstenRebuildCooldown;

        public override void PostUpdate()
        {
            TungstenArmorChange tungsten = ModContent.GetInstance<TungstenArmorChange>();

            if (!tungsten.IsWearingEntireSet(Player))
            {
                TungstenBaseDefense = 0f;
                TungstenTemporaryDefense = 0f;
                TungstenRebuildCooldown = 0;
                return;
            }

            float maximumDefense = TungstenBaseDefense;

            if (TungstenTemporaryDefense > maximumDefense)
                TungstenTemporaryDefense = maximumDefense;

            if (TungstenRebuildCooldown > 0)
            {
                TungstenRebuildCooldown--;
                return;
            }

            TungstenTemporaryDefense += 2f / 60f;

            if (TungstenTemporaryDefense > maximumDefense)
                TungstenTemporaryDefense = maximumDefense;
        }
    }
}
