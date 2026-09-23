using Microsoft.Xna.Framework;
using OddModName.Common.GlobalNPCs;
using OddModName.Content.Infusions;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Content.Buffs
{
    public class ClarityCursed : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.Silenced;

        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
        }

        public override void Update(NPC npc, ref int buffIndex)
        {
            npc.velocity *= 0.25f;

            if (Main.rand.NextBool(5))
            {
                Dust dust = Dust.NewDustDirect(
                    npc.position,
                    npc.width,
                    npc.height,
                    DustID.PurpleTorch,
                    0f,
                    0f,
                    100,
                    Color.MediumPurple,
                    1.2f
                );

                dust.noGravity = true;
                dust.velocity *= 0.3f;
            }

            npc.GetGlobalNPC<InfusionGlobalNPC>().InfusionEffect = InfusionID.Clarity;
        }
    }
}
