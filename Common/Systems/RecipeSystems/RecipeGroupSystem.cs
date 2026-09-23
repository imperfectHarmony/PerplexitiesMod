using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Common.Systems.RecipeSystems
{
    public class RecipeGroupSystem : ModSystem
    {
        // prehardmode
        public static int CopperOrTin;

        public static int SilverOrTungsten;
        public static int GoldOrPlatinum;
        public static int DemoniteOrCrimtaneBar;
        public static int DemoniteOrCrimtaneOre;
        public static int RottenChunkOrVertebrae;
        public static int VileMushroomOrViciousMushroom;
        public static int ShadowScaleOrTissueSample;
        public static int VilePowderOrViciousPowder;

        // hardmode
        public static int PalladiumOrCobalt;

        public static int MythrilorOrichalcum;
        public static int AdamantiteOrTitanium;
        public static int MechBossSoul;
        public static int LunarFragment;

        // misc
        public static int FishingBobber;

        public static int Herbs;

        public override void AddRecipeGroups()
        {
            CopperOrTin = RecipeGroup.RegisterGroup(
                "YourMod:CopperOrTin",
                new RecipeGroup(() => "Any Copper Bar", ItemID.CopperBar, ItemID.TinBar)
            );

            SilverOrTungsten = RecipeGroup.RegisterGroup(
                "YourMod:SilverOrTungsten",
                new RecipeGroup(() => "Any Silver Bar", ItemID.SilverBar, ItemID.TungstenBar)
            );

            GoldOrPlatinum = RecipeGroup.RegisterGroup(
                "YourMod:GoldOrPlatinum",
                new RecipeGroup(() => "Any Gold Bar", ItemID.GoldBar, ItemID.PlatinumBar)
            );

            DemoniteOrCrimtaneBar = RecipeGroup.RegisterGroup(
                "YourMod:DemoniteOrCrimtane",
                new RecipeGroup(() => "Any Evil Bar", ItemID.DemoniteBar, ItemID.CrimtaneBar)
            );

            DemoniteOrCrimtaneOre = RecipeGroup.RegisterGroup(
                "YourMod:DemoniteOrCrimtane",
                new RecipeGroup(() => "Any Evil Ore", ItemID.DemoniteOre, ItemID.CrimtaneOre)
            );

            RottenChunkOrVertebrae = RecipeGroup.RegisterGroup(
                "YourMod:RottenChunkOrVertebrae",
                new RecipeGroup(() => "Any Evil Material", ItemID.RottenChunk, ItemID.Vertebrae)
            );

            VileMushroomOrViciousMushroom = RecipeGroup.RegisterGroup(
                "YourMod:VileMushroomOrViciousMushroom",
                new RecipeGroup(
                    () => "Any Evil Mushroom",
                    ItemID.VileMushroom,
                    ItemID.ViciousMushroom
                )
            );

            ShadowScaleOrTissueSample = RecipeGroup.RegisterGroup(
                "YourMod:ShadowScaleOrTissueSample",
                new RecipeGroup(
                    () => "Any Evil Boss Material",
                    ItemID.ShadowScale,
                    ItemID.TissueSample
                )
            );

            VilePowderOrViciousPowder = RecipeGroup.RegisterGroup(
                "YourMod:VilePowderOrViciousPowder",
                new RecipeGroup(() => "Any Evil Powder", ItemID.VilePowder, ItemID.ViciousPowder)
            );

            PalladiumOrCobalt = RecipeGroup.RegisterGroup(
                "YourMod:PalladiumOrCobalt",
                new RecipeGroup(() => "Any Cobalt Bar", ItemID.PalladiumBar, ItemID.CobaltBar)
            );

            MythrilorOrichalcum = RecipeGroup.RegisterGroup(
                "YourMod:MythrilOrOrichalcum",
                new RecipeGroup(() => "Any Mythril Bar", ItemID.MythrilBar, ItemID.OrichalcumBar)
            );

            AdamantiteOrTitanium = RecipeGroup.RegisterGroup(
                "YourMod:AdamantiteOrTitanium",
                new RecipeGroup(() => "Any Titanium Bar", ItemID.AdamantiteBar, ItemID.TitaniumBar)
            );

            MechBossSoul = RecipeGroup.RegisterGroup(
                "YourMod:MechBossSoul",
                new RecipeGroup(
                    () => "Any Mechanical Boss Soul",
                    ItemID.SoulofFright,
                    ItemID.SoulofMight,
                    ItemID.SoulofSight
                )
            );

            LunarFragment = RecipeGroup.RegisterGroup(
                "YourMod:LunarFragment",
                new RecipeGroup(
                    () => "Any Lunar Fragment",
                    ItemID.FragmentNebula,
                    ItemID.FragmentSolar,
                    ItemID.FragmentStardust,
                    ItemID.FragmentVortex
                )
            );

            FishingBobber = RecipeGroup.RegisterGroup(
                "YourMod:FishingBobber",
                new RecipeGroup(
                    () => "Any Fishing Bobber",
                    ItemID.FishingBobber,
                    ItemID.FishingBobberGlowingArgon,
                    ItemID.FishingBobberGlowingKrypton,
                    ItemID.FishingBobberGlowingLava,
                    ItemID.FishingBobberGlowingRainbow,
                    ItemID.FishingBobberGlowingStar,
                    ItemID.FishingBobberGlowingViolet,
                    ItemID.FishingBobberGlowingXenon
                )
            );

            Herbs = RecipeGroup.RegisterGroup(
                "YourMod:Herbs",
                new RecipeGroup(
                    () => "Any Herbs",
                    ItemID.Daybloom,
                    ItemID.Moonglow,
                    ItemID.Blinkroot,
                    ItemID.Deathweed,
                    ItemID.Waterleaf,
                    ItemID.Fireblossom,
                    ItemID.Shiverthorn
                )
            );
        }
    }
}
