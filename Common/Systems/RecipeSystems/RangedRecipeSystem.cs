using OddModName.Common.Configs;
using OddModName.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Common.Systems.RecipeSystems
{
    public class RangedRecipeSystem : ModSystem
    {
        public override void AddRecipes()
        {
            var config = ModContent.GetInstance<OddModServerConfig>();

            if (!config.QoL.EnableExtraRecipes)
                return;

            ////// weapons
            //// ranged

            // blood rain bow
            Recipe
                .Create(ItemID.BloodRainBow)
                .AddIngredient(ItemID.WoodenBow, 1)
                .AddIngredient(ItemID.BloodMoonStarter, 1)
                .AddIngredient(ItemID.FallenStar, 5)
                .AddTile(TileID.Anvils)
                .AddCondition(Condition.BloodMoon)
                .Register();

            // marrow
            Recipe
                .Create(ItemID.Marrow)
                .AddIngredient(ItemID.Bone, 15)
                .AddIngredient<BoneShards>(7)
                .AddIngredient(ItemID.WoodenBow, 1)
                .AddIngredient(ItemID.SoulofNight, 5)
                .AddIngredient(ItemID.BoneArrow, 5)
                .AddTile(TileID.MythrilAnvil)
                .Register();

            // pulse bow
            Recipe
                .Create(ItemID.PulseBow)
                .AddIngredient(ItemID.ShroomiteBar, 12)
                .AddIngredient(ItemID.Ectoplasm, 5)
                .AddTile(TileID.MythrilAnvil)
                .Register();

            // revolver
            Recipe
                .Create(ItemID.Revolver)
                .AddRecipeGroup(RecipeGroupSystem.GoldOrPlatinum, 5)
                .AddIngredient(ItemID.FlintlockPistol, 1)
                .AddTile(TileID.Anvils)
                .Register();

            // gatligator
            Recipe
                .Create(ItemID.Gatligator)
                .AddRecipeGroup(RecipeGroupSystem.PalladiumOrCobalt, 6)
                .AddIngredient(ItemID.QuadBarrelShotgun, 1)
                .AddTile(TileID.Anvils)
                .Register();

            // uzi
            Recipe
                .Create(ItemID.Uzi)
                .AddRecipeGroup(RecipeGroupSystem.AdamantiteOrTitanium, 12)
                .AddIngredient(ItemID.EmptyBullet, 32)
                .AddIngredient(ItemID.IllegalGunParts, 1)
                .AddIngredient(ItemID.Cog, 5)
                .AddTile(TileID.MythrilAnvil)
                .Register();

            // paintball gun
            Recipe
                .Create(ItemID.PainterPaintballGun)
                .AddRecipeGroup(RecipeGroupSystem.GoldOrPlatinum, 5)
                .AddIngredient(ItemID.IllegalGunParts, 1)
                .AddIngredient(ItemID.PaintSprayer, 1)
                .AddIngredient(ItemID.WhitePaint, 50)
                .AddTile(TileID.Anvils)
                .Register();

            // toxikarp
            Recipe
                .Create(ItemID.Toxikarp)
                .AddIngredient(ItemID.Ebonkoi, 1)
                .AddIngredient(ItemID.CursedFlame, 5)
                .AddIngredient(ItemID.SoulofNight, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();

            // coin gun
            Recipe
                .Create(ItemID.CoinGun)
                .AddIngredient(ItemID.PlatinumCoin, 1)
                .AddIngredient(ItemID.Minishark)
                .AddIngredient(ItemID.IllegalGunParts, 1)
                .AddRecipeGroup(RecipeGroupSystem.AdamantiteOrTitanium, 12)
                .AddTile(TileID.MythrilAnvil)
                .Register();

            // ale tosser
            Recipe
                .Create(ItemID.AleThrowingGlove)
                .AddIngredient(ItemID.Ale, 5)
                .AddIngredient(ItemID.Silk, 5)
                .AddTile(TileID.Anvils)
                .Register();

            // blowpipe
            Recipe
                .Create(ItemID.Blowpipe)
                .AddIngredient(ItemID.BambooBlock, 10)
                .AddIngredient(ItemID.Silk, 5)
                .AddIngredient<OvergrownMush>(3)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
