using OddModName.Common.Configs;
using OddModName.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Common.Systems.RecipeSystems
{
    public class ToolRecipeSystem : ModSystem
    {
        public override void AddRecipes()
        {
            var config = ModContent.GetInstance<OddModServerConfig>();

            if (!config.QoL.EnableExtraRecipes)
                return;

            ////// tools

            //// mining

            // bone pickaxe
            Recipe
                .Create(ItemID.BonePickaxe)
                .AddIngredient<BoneShards>(15)
                .AddIngredient(ItemID.Cobweb, 10)
                .AddTile(TileID.Anvils)
                .AddCondition(Condition.InGraveyard)
                .Register();

            //// solar flare drill
            //Recipe.Create(ItemID.SolarFlareDrill)
            //    .AddIngredient(ItemID.LunarBar, 10)
            //    .AddIngredient(ItemID.FragmentSolar, 12)
            //    .Register();

            //// nebula drill
            //Recipe.Create(ItemID.NebulaDrill)
            //    .AddIngredient(ItemID.LunarBar, 10)
            //    .AddIngredient(ItemID.FragmentNebula, 12);

            //// stardust drill
            //Recipe.Create(ItemID.StardustDrill)
            //    .AddIngredient(ItemID.LunarBar, 10)
            //    .AddIngredient(ItemID.FragmentStardust, 12)
            //    .Register();

            //// vortex drill
            //Recipe.Create(ItemID.VortexDrill)
            //    .AddIngredient(ItemID.LunarBar, 10)
            //    .AddIngredient(ItemID.FragmentVortex, 12)
            //    .Register();

            // the axe
            Recipe
                .Create(ItemID.TheAxe)
                .AddIngredient(ItemID.SparkleGuitar, 1)
                .AddIngredient(ItemID.ChlorophyteBar, 5)
                .AddTile(TileID.MythrilAnvil)
                .AddCondition(Condition.NearShimmer)
                .Register();

            //// hooks

            // web slinger
            Recipe
                .Create(ItemID.WebSlinger)
                .AddIngredient(ItemID.Cobweb, 50)
                .AddIngredient(ItemID.Hook, 1)
                .AddTile(TileID.WorkBenches)
                .Register();

            // bat hook
            Recipe
                .Create(ItemID.BatHook)
                .AddIngredient(ItemID.DarkShard, 1)
                .AddIngredient(ItemID.BrokenBatWing, 1)
                .AddIngredient(ItemID.Chain, 5)
                .AddTile(TileID.MythrilAnvil)
                .Register();

            //// fishing rods

            // fiberglass fishing pole
            Recipe
                .Create(ItemID.FiberglassFishingPole)
                .AddIngredient(ItemID.Glass, 15)
                .AddIngredient(ItemID.JungleSpores, 5)
                .AddIngredient<OvergrownMush>(5)
                .AddTile(TileID.GlassKiln)
                .Register();

            // scarab fishing rod
            Recipe
                .Create(ItemID.ScarabFishingRod)
                .AddIngredient(ItemID.ReinforcedFishingPole, 1)
                .AddIngredient(ItemID.ScarabBomb, 1)
                .AddIngredient(ItemID.Amber, 5)
                .AddIngredient(ItemID.FossilOre, 10)
                .AddTile(TileID.Anvils)
                .Register();

            // sitting ducks fishing pole
            Recipe
                .Create(ItemID.SittingDucksFishingRod)
                .AddIngredient(ItemID.ReinforcedFishingPole, 1)
                .AddIngredient(ItemID.JourneymanBait, 10)
                .AddIngredient(ItemID.Feather, 5)
                .AddTile(TileID.WorkBenches)
                .Register();

            // golden fishing rod
            Recipe
                .Create(ItemID.GoldenFishingRod)
                .AddRecipeGroup(RecipeGroupSystem.GoldOrPlatinum, 20)
                .AddIngredient(ItemID.MasterBait, 10)
                .AddRecipeGroup(RecipeGroupSystem.FishingBobber, 1)
                .AddTile(TileID.Anvils)
                .Register();

            // hotline fishing hook
            Recipe
                .Create(ItemID.HotlineFishingHook)
                .AddIngredient(ItemID.HellstoneBar, 15)
                .AddIngredient(ItemID.Obsidian, 20)
                .AddIngredient<InfernalDetritus>(5)
                .AddIngredient(ItemID.LavaFishingHook, 1)
                .AddRecipeGroup(RecipeGroupSystem.FishingBobber, 1)
                .AddTile(TileID.Anvils)
                .Register();

            //// mobility

            // umbrella
            Recipe
                .Create(ItemID.Umbrella)
                .AddIngredient(ItemID.Silk, 12)
                .AddRecipeGroup(RecipeGroupID.IronBar, 7)
                .AddTile(TileID.Loom)
                .Register();

            // snake charmer's flute
            Recipe
                .Create(ItemID.MysticCoilSnake)
                .AddIngredient(ItemID.FossilOre, 20)
                .AddIngredient(ItemID.Rope, 100)
                .AddIngredient(ItemID.Amber, 5);

            // ice mirror
            Recipe
                .Create(ItemID.MagicMirror)
                .AddIngredient(ItemID.Glass, 10)
                .AddIngredient(ItemID.IceBlock, 20)
                .AddIngredient(ItemID.FallenStar, 5)
                .AddIngredient(ItemID.Sapphire, 5)
                .AddIngredient<FrostwornScraps>(5)
                .AddTile(TileID.IceMachine)
                .Register();

            // magic mirror
            Recipe
                .Create(ItemID.MagicMirror)
                .AddIngredient(ItemID.Glass, 10)
                .AddRecipeGroup(RecipeGroupSystem.GoldOrPlatinum, 10)
                .AddIngredient(ItemID.FallenStar, 5)
                .AddIngredient(ItemID.Diamond, 2)
                .AddTile(TileID.Anvils)
                .Register();

            // magic conch
            Recipe
                .Create(ItemID.MagicConch)
                .AddIngredient(ItemID.ShellPileBlock, 20)
                .AddIngredient(ItemID.TeleportationPylonOcean, 1)
                .AddIngredient(ItemID.FossilOre, 10)
                .AddIngredient(ItemID.RecallPotion, 1)
                .AddTile(TileID.HeavyWorkBench)
                .Register();

            // demon conch
            Recipe
                .Create(ItemID.DemonConch)
                .AddIngredient(ItemID.AshBlock, 20)
                .AddIngredient(ItemID.MagmaStone, 1)
                .AddIngredient<InfernalDetritus>(5)
                .AddIngredient(ItemID.HellstoneBar, 10)
                .AddIngredient(ItemID.PotionOfReturn, 1)
                .AddTile(TileID.Hellforge)
                .Register();

            // rod of discord
            Recipe
                .Create(ItemID.RodofDiscord)
                .AddIngredient(ItemID.ChaosFish, 5)
                .AddIngredient(ItemID.SoulofLight, 20)
                .AddIngredient(ItemID.LightShard, 2)
                .AddIngredient(ItemID.CrystalShard, 25)
                .AddTile(TileID.CrystalBall)
                .AddCondition(Condition.NearShimmer)
                .Register();

            //// building

            // leaf wand
            Recipe
                .Create(ItemID.LeafWand)
                .AddIngredient(ItemID.Acorn, 5)
                .AddRecipeGroup(RecipeGroupID.Wood, 10)
                .AddIngredient<OvergrownMush>(5)
                .AddTile(TileID.LivingLoom)
                .Register();

            // living wood wand
            Recipe
                .Create(ItemID.LeafWand)
                .AddIngredient(ItemID.Acorn, 5)
                .AddRecipeGroup(RecipeGroupID.Wood, 10)
                .AddIngredient<OvergrownMush>(5)
                .AddTile(TileID.LivingLoom)
                .Register();

            // mahogany leaf wand
            Recipe
                .Create(ItemID.LeafWand)
                .AddIngredient(ItemID.Acorn, 5)
                .AddIngredient(ItemID.RichMahogany, 10)
                .AddIngredient<OvergrownMush>(5)
                .AddTile(TileID.LivingLoom)
                .Register();

            // mahogany wood wand
            Recipe
                .Create(ItemID.LeafWand)
                .AddIngredient(ItemID.Acorn, 5)
                .AddIngredient(ItemID.RichMahogany, 10)
                .AddIngredient<OvergrownMush>(5)
                .AddTile(TileID.LivingLoom)
                .Register();

            //// liquid

            // bottomless water bucket
            Recipe
                .Create(ItemID.BottomlessBucket)
                .AddIngredient(ItemID.WaterBucket, 99)
                .AddIngredient(ItemID.ClosedVoidBag)
                .Register();

            // bottomless lava bucket
            Recipe
                .Create(ItemID.BottomlessLavaBucket)
                .AddIngredient(ItemID.LavaBucket, 99)
                .AddIngredient(ItemID.ClosedVoidBag)
                .Register();

            // bottomless honey bucket
            Recipe
                .Create(ItemID.BottomlessHoneyBucket)
                .AddIngredient(ItemID.HoneyBucket, 99)
                .AddIngredient(ItemID.ClosedVoidBag)
                .Register();

            //// misc

            // golden bug net
            Recipe
                .Create(ItemID.GoldenBugNet)
                .AddIngredient(ItemID.FireproofBugNet)
                .AddRecipeGroup(RecipeGroupSystem.GoldOrPlatinum, 10)
                .AddIngredient(ItemID.GoldCoin, 10)
                .AddIngredient(ItemID.MasterBait, 5)
                .AddTile(TileID.Anvils)
                .Register();

            // staff of regrowth
            Recipe
                .Create(ItemID.StaffofRegrowth)
                .AddIngredient(ItemID.JungleSpores, 15)
                .AddIngredient(ItemID.JungleRose, 1)
                .AddIngredient<OvergrownMush>(5)
                .AddTile(TileID.Bottles)
                .Register();

            // binoculars
            Recipe
                .Create(ItemID.Binoculars)
                .AddIngredient(ItemID.Lens, 4)
                .AddRecipeGroup(RecipeGroupSystem.CopperOrTin, 7)
                .AddTile(TileID.WorkBenches)
                .AddCondition(Condition.DownedEyeOfCthulhu)
                .Register();
        }
    }
}
