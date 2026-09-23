using OddModName.Content.Buffs.UnstableConcoctions;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Content.Concoctions
{
    public static class ConcoctionPool
    {
        public static readonly ConcoctionEffect[] Effects =
        {
            // Buffs
            new ConcoctionEffect(ModContent.BuffType<VolatileVitality>(), 60 * 60 * 3, true, -7),
            new ConcoctionEffect(
                ModContent.BuffType<AdrenalInjectionBuff>(),
                60 * 60 * 2,
                true,
                -8
            ),
            new ConcoctionEffect(
                ModContent.BuffType<FortifiedCarapaceBuff>(),
                60 * 60 * 3,
                true,
                -6
            ),
            new ConcoctionEffect(
                ModContent.BuffType<PhotosynesthesiaBuff>(),
                60 * 60 * 3,
                true,
                -5
            ),
            new ConcoctionEffect(
                ModContent.BuffType<ConditionedPolyphagia>(),
                60 * 60 * 2,
                true,
                -9
            ),
            new ConcoctionEffect(ModContent.BuffType<SecondWind>(), 60 * 60 * 3, true, -10),
            // Debuffs
            new ConcoctionEffect(
                ModContent.BuffType<ChemicalScaldingDebuff>(),
                60 * 60 * 2,
                false,
                3
            ),
            new ConcoctionEffect(BuffID.VortexDebuff, 60 * 60 * 1, false, 2),
            new ConcoctionEffect(ModContent.BuffType<NeuralApathyDebuff>(), 60 * 60 * 2, false, 5),
            new ConcoctionEffect(BuffID.Blackout, 60 * 60 * 2, false, 1),
            new ConcoctionEffect(BuffID.Shimmer, 60 * 60 * 1, false, 1),
        };
    }
}
