using OddModName.Common.Configs;
using Terraria;
using Terraria.ModLoader;

namespace OddModName.Common.Systems.RecipeSystems
{
    internal class AntiShimmerMeasuresSystem : ModSystem
    {
        public override void PostAddRecipes()
        {
            var config = ModContent.GetInstance<OddModServerConfig>();

            if (!config.QoL.EnableExtraRecipes)
                return;

            foreach (Recipe recipe in Main.recipe)
            {
                if (recipe.Mod == Mod)
                    recipe.DisableDecraft();
            }
        }
    }
}
