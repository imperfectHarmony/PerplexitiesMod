using OddModName.Common.Configs;
using OddModName.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Common.Systems.RecipeSystems
{
    public class FurnitureRecipeSystem : ModSystem
    {
        public override void AddRecipes()
        {
            var config = ModContent.GetInstance<OddModServerConfig>();
            if (!config.QoL.EnableExtraRecipes)
                return;

            // bat statue
            Recipe
                .Create(ItemID.BatStatue)
                .AddIngredient(ItemID.StoneBlock, 50)
                .AddTile(TileID.HeavyWorkBench)
                .Register();

            // sky mill
            Recipe
                .Create(ItemID.SkyMill)
                .AddIngredient(ItemID.SunplateBlock, 20)
                .AddIngredient(ItemID.Cloud, 10)
                .AddTile(TileID.HeavyWorkBench)
                .Register();

            // bast statue
            Recipe
                .Create(ItemID.CatBast)
                .AddIngredient(ItemID.Obsidian, 10)
                .AddIngredient(ItemID.Ruby, 2)
                .AddIngredient(ItemID.FossilOre, 5)
                .AddTile(TileID.HeavyWorkBench)
                .Register();

            // living loom
            Recipe
                .Create(ItemID.LivingLoom)
                .AddIngredient(ItemID.Vine, 5)
                .AddIngredient<OvergrownMush>(3)
                .AddIngredient(ItemID.Wood, 25)
                .AddIngredient(ItemID.FallenStar, 5)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}
