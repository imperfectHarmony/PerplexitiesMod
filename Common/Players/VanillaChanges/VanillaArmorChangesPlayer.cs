using OddModName.Common.Configs;
using OddModName.Content.Items.VanillaArmorChanges;
using Terraria;
using Terraria.ModLoader;

namespace OddModName.Common.Players.VanillaChanges
{
    public class VanillaArmorChangesPlayer : ModPlayer
    {
        public override void PostUpdateEquips()
        {
            if (!ModContent.GetInstance<OddModServerConfig>().QoL.EnableArmorChanges)
                return;

            VanillaArmorChangeManager.ApplyIndividualPieceEffects(Player);
            VanillaArmorChangeManager.PostUpdateEquips(Player);
            VanillaArmorChangeManager.TryApplySetBonus(Player);
        }

        public override void PostUpdate()
        {
            if (!ModContent.GetInstance<OddModServerConfig>().QoL.EnableArmorChanges)
                return;

            VanillaArmorChangeManager.PostUpdate(Player);
        }

        public override void OnHitNPCWithItem(
            Item item,
            NPC target,
            NPC.HitInfo hit,
            int damageDone
        )
        {
            if (!ModContent.GetInstance<OddModServerConfig>().QoL.EnableArmorChanges)
                return;

            VanillaArmorChangeManager.OnHitNPCWithItem(Player, item, target, hit, damageDone);
        }

        public override void OnHitNPCWithProj(
            Projectile proj,
            NPC target,
            NPC.HitInfo hit,
            int damageDone
        )
        {
            if (!ModContent.GetInstance<OddModServerConfig>().QoL.EnableArmorChanges)
                return;

            VanillaArmorChangeManager.OnHitNPCWithProj(Player, proj, target, hit, damageDone);
        }

        public override void ModifyHurt(ref Player.HurtModifiers modifiers)
        {
            if (!ModContent.GetInstance<OddModServerConfig>().QoL.EnableArmorChanges)
                return;

            VanillaArmorChangeManager.ModifyHurt(Player, ref modifiers);
        }

        public override void OnHitByNPC(NPC npc, Player.HurtInfo hurtInfo)
        {
            if (!ModContent.GetInstance<OddModServerConfig>().QoL.EnableArmorChanges)
                return;

            VanillaArmorChangeManager.OnHitByNPC(Player, npc, hurtInfo);
        }

        public override void OnHitByProjectile(Projectile proj, Player.HurtInfo hurtInfo)
        {
            if (!ModContent.GetInstance<OddModServerConfig>().QoL.EnableArmorChanges)
                return;

            VanillaArmorChangeManager.OnHitByProjectile(Player, proj, hurtInfo);
        }
    }
}
