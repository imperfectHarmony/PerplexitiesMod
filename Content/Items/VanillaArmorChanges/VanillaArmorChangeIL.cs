using Mono.Cecil.Cil;
using MonoMod.Cil;
using OddModName.Common.Configs;
using Terraria;
using Terraria.ModLoader;

namespace OddModName.Content.Items.VanillaArmorChanges
{
    public class VanillaArmorChangeIL : ModSystem
    {
        public override void Load()
        {
            IL_Player.UpdateArmorSets += ModifyUpdateArmorSets;
        }

        public override void Unload()
        {
            IL_Player.UpdateArmorSets -= ModifyUpdateArmorSets;
        }

        private void ModifyUpdateArmorSets(ILContext il)
        {
            var c = new ILCursor(il);

            // Move past vanilla's:
            // player.setBonus = "";
            c.GotoNext(MoveType.After, instruction => instruction.MatchStfld<Player>("setBonus"));

            ILLabel vanilla = c.DefineLabel();

            c.Emit(OpCodes.Ldarg_0);

            c.EmitDelegate(
                (Player player) =>
                {
                    if (!ModContent.GetInstance<OddModServerConfig>().QoL.EnableArmorChanges)
                    {
                        return false;
                    }

                    return VanillaArmorChangeManager.TryApplySetBonus(player);
                }
            );

            c.Emit(OpCodes.Brfalse, vanilla);

            c.Emit(OpCodes.Ret);

            vanilla.Target = c.Next;
        }
    }
}
