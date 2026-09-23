using OddModName.Common.Configs;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Common.Systems.RecipeSystems
{
    public class SummonerRecipeSystem : ModSystem
    {
        public override void AddRecipes()
        {
            var config = ModContent.GetInstance<OddModServerConfig>();

            if (!config.QoL.EnableExtraRecipes)
                return;

            ////// weapons
            //// summoner

            // finch staff
            Recipe
                .Create(ItemID.BabyBirdStaff)
                .AddRecipeGroup(RecipeGroupID.Birds, 1)
                .AddRecipeGroup(RecipeGroupID.Wood, 12)
                .AddIngredient(ItemID.Acorn, 5)
                .AddTile(TileID.WorkBenches)
                .Register();

            // slime staff
            Recipe
                .Create(ItemID.SlimeStaff)
                .AddRecipeGroup(RecipeGroupID.Wood, 12)
                .AddIngredient(ItemID.Gel, 200)
                .AddTile(TileID.WorkBenches)
                .Register();

            // pirate staff
            Recipe
                .Create(ItemID.PirateStaff)
                .AddIngredient(ItemID.Cutlass)
                .AddIngredient(ItemID.FlintlockPistol)
                .AddIngredient(ItemID.MusketBall, 100)
                .AddRecipeGroup(RecipeGroupID.Wood, 12)
                .AddIngredient(ItemID.SoulofFlight, 5)
                .AddTile(TileID.MythrilAnvil)
                .Register();

            // daedly sphere staff
            Recipe
                .Create(ItemID.DeadlySphereStaff)
                .AddIngredient(ItemID.SpikyBall, 100)
                .AddIngredient(ItemID.SoulofFright, 15)
                .AddIngredient(ItemID.Cog, 10)
                .AddTile(TileID.MythrilAnvil)
                .AddCondition(Condition.DownedPlantera)
                .Register();
        }
    }
}
