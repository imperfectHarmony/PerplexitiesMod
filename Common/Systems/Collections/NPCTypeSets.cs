using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Systems.Collections
{
    [ReinitializeDuringResizeArrays]
    public static class NPCTypeSets
    {
        private static SetFactory Factory = NPCID.Sets.Factory;

        public static bool[] Skeletons = Factory
            .CreateNamedSet("Skeletons")
            .RegisterBoolSet(
                NPCID.Skeleton,
                NPCID.HeadacheSkeleton,
                NPCID.MisassembledSkeleton,
                NPCID.PantlessSkeleton,
                NPCID.BoneThrowingSkeleton,
                NPCID.BoneThrowingSkeleton2,
                NPCID.BoneThrowingSkeleton3,
                NPCID.BoneThrowingSkeleton4,
                NPCID.SkeletonTopHat,
                NPCID.SkeletonAstonaut,
                NPCID.SkeletonAlien,
                NPCID.ArmoredSkeleton,
                NPCID.SkeletonArcher,
                NPCID.GreekSkeleton,
                NPCID.SporeSkeleton,
                NPCID.UndeadMiner
            );

        public static bool[] HellEnemies = Factory
            .CreateNamedSet("HellEnemies")
            .RegisterBoolSet(
                NPCID.Demon,
                NPCID.VoodooDemon,
                NPCID.Hellbat,
                NPCID.Lavabat,
                NPCID.RedDevil,
                NPCID.FireImp,
                NPCID.BoneSerpentBody,
                NPCID.BoneSerpentHead,
                NPCID.BoneSerpentTail
            );

        public static bool[] UndergroundJungleEnemies = Factory
            .CreateNamedSet("UndergroundJungleEnemies")
            .RegisterBoolSet(
                NPCID.Hornet,
                NPCID.HornetFatty,
                NPCID.HornetHoney,
                NPCID.HornetLeafy,
                NPCID.HornetSpikey,
                NPCID.HornetStingy,
                //NPCID.BigHornetFatty,
                //NPCID.BigHornetHoney,
                //NPCID.BigHornetLeafy,
                //NPCID.BigHornetSpikey,
                //NPCID.BigHornetStingy,
                //NPCID.LittleHornetFatty,
                //NPCID.LittleHornetHoney,
                //NPCID.LittleHornetLeafy,
                //NPCID.LittleHornetSpikey,
                //NPCID.LittleHornetStingy,
                NPCID.MossHornet,
                //NPCID.BigMossHornet,
                //NPCID.GiantMossHornet,
                //NPCID.LittleMossHornet,
                //NPCID.TinyMossHornet,
                //NPCID.JungleSlime,
                NPCID.SpikedJungleSlime,
                NPCID.ManEater,
                NPCID.AngryTrapper,
                NPCID.Moth
            );

        public static bool[] Antlions = Factory
            .CreateNamedSet("Antlions")
            .RegisterBoolSet(
                NPCID.Antlion,
                NPCID.FlyingAntlion,
                NPCID.GiantFlyingAntlion,
                NPCID.GiantWalkingAntlion,
                NPCID.WalkingAntlion
            );

        public static bool[] IceEnemies = Factory
            .CreateNamedSet("IceEnemies")
            .RegisterBoolSet(
                NPCID.IceBat,
                NPCID.IceElemental,
                NPCID.IceGolem,
                NPCID.ArmoredViking,
                NPCID.UndeadViking
            );
    }
}
