using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Content.Buffs
{
    public class EnhancedElectrifiedDebuff : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.Electrified;

        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
            Main.debuff[Type] = true;
        }

        public override void Update(NPC npc, ref int buffIndex)
        {
            npc.GetGlobalNPC<EnhancedElectrifiedDebuffGlobalNPC>().ElectrifiedActive = true;
        }
    }

    public class EnhancedElectrifiedDebuffGlobalNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;

        public bool ElectrifiedActive;

        public override void ResetEffects(NPC npc)
        {
            ElectrifiedActive = false;
        }

        public override void UpdateLifeRegen(NPC npc, ref int damage)
        {
            if (ElectrifiedActive)
            {
                // If lifeRegen is positive, clear it first so it doesn't heal
                if (npc.lifeRegen > 0)
                {
                    npc.lifeRegen = 0;
                }

                npc.lifeRegen -= 60;
                damage = 5;
            }
        }

        public override void PostAI(NPC npc)
        {
            if (!ElectrifiedActive)
                return;

            // client only
            if (Main.dedServ)
                return;

            if (Main.rand.NextBool(4))
                SpawnElectricDust(npc);
        }

        private void SpawnElectricDust(NPC npc)
        {
            Vector2 center = npc.Center;

            for (int i = 0; i < Main.rand.Next(1, 3); i++)
            {
                Vector2 position =
                    center + Main.rand.NextVector2Circular(npc.width * 0.45f, npc.height * 0.45f);

                Dust dust = Dust.NewDustPerfect(
                    position,
                    DustID.Electric,
                    Main.rand.NextVector2Circular(1.5f, 1.5f),
                    100,
                    Color.DeepSkyBlue,
                    Main.rand.NextFloat(0.7f, 1.1f)
                );

                dust.noGravity = true;
            }
        }
    }
}
