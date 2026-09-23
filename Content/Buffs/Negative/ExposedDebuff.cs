using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Content.Buffs.Negative
{
    public class ExposedDebuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
        }
    }

    public class ExposedGlobalNPC : GlobalNPC
    {
        public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers)
        {
            if (npc.HasBuff<ExposedDebuff>())
            {
                modifiers.FinalDamage *= 1.1f;
            }
        }
    }
}
