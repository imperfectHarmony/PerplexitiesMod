using OddModName.Content.Infusions;
using Terraria;
using Terraria.ModLoader;

namespace OddModName.Common.GlobalNPCs
{
    public class InfusionGlobalNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;

        public InfusionID InfusionEffect = InfusionID.None;

        public override void ResetEffects(NPC npc)
        {
            InfusionEffect = InfusionID.None;
        }

        public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers)
        {
            if (InfusionEffect == InfusionID.None)
                return;

            InfusionDefinition definition = InfusionLoader.GetOrDefault(InfusionEffect);

            definition.ModifyNPCIncomingHit(npc, ref modifiers);
        }

        public override void ModifyHitPlayer(
            NPC npc,
            Player target,
            ref Player.HurtModifiers modifiers
        )
        {
            if (InfusionEffect == InfusionID.None)
                return;

            InfusionDefinition definition = InfusionLoader.GetOrDefault(InfusionEffect);

            definition.ModifyNPCOutgoingHit(npc, target, ref modifiers);
        }
    }
}
