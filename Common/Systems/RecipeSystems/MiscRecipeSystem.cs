using OddModName.Common.Configs;
using OddModName.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Common.Systems.RecipeSystems
{
    public class MiscRecipeSysten : ModSystem
    {
        public override void AddRecipes()
        {
            var config = ModContent.GetInstance<OddModServerConfig>();
            if (!config.QoL.EnableExtraRecipes)
                return;

            // jungle rose
            Recipe
                .Create(ItemID.JungleRose)
                .AddIngredient(ItemID.Moonglow, 1)
                .AddIngredient(ItemID.JungleSpores, 3)
                .AddIngredient<OvergrownMush>(5)
                .Register();

            // water from sinks
            Recipe
                .Create(ItemID.WaterBucket)
                .AddIngredient(ItemID.EmptyBucket, 1)
                .AddTile(TileID.Sinks)
                .Register();

            // shadow key
            Recipe
                .Create(ItemID.ShadowKey)
                .AddIngredient(ItemID.GoldenKey, 1)
                .AddIngredient(ItemID.Obsidian, 15)
                .AddIngredient(ItemID.Bone, 25)
                .AddTile(TileID.Anvils)
                .Register();

            // leather
            Recipe
                .Create(ItemID.Leather)
                .AddIngredient(ItemID.Vertebrae, 5)
                .AddTile(TileID.Loom)
                .Register();
        }
    }
}
