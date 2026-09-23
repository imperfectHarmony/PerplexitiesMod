using OddModName.Common.Configs;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Common.Systems.RecipeSystems
{
    public class ConsumableRecipeSystem : ModSystem
    {
        public override void AddRecipes()
        {
            var config = ModContent.GetInstance<OddModServerConfig>();

            if (!config.QoL.EnableExtraRecipes)
                return;

            ////// consumables

            Recipe
                .Create(ItemID.LifeCrystal)
                .AddIngredient(ItemID.Ruby, 5)
                .AddIngredient(ItemID.HealingPotion, 2)
                .AddIngredient(ItemID.FallenStar, 5)
                .AddTile(TileID.DemonAltar)
                .Register();
        }
    }
}
