using OddModName.Common.Configs;
using OddModName.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Common.Systems.RecipeSystems
{
    public class AccessoryRecipeSystem : ModSystem
    {
        public override void AddRecipes()
        {
            var config = ModContent.GetInstance<OddModServerConfig>();

            if (!config.QoL.EnableExtraRecipes)
                return;

            ////// accessories

            //// movement

            // anklet of the wind
            Recipe
                .Create(ItemID.AnkletoftheWind)
                .AddIngredient(ItemID.Aglet, 1)
                .AddIngredient(ItemID.PinkGel, 5)
                .AddIngredient(ItemID.JungleSpores, 5)
                .AddIngredient<OvergrownMush>(3)
                .AddIngredient(ItemID.SwiftnessPotion, 3)
                .AddTile(TileID.TinkerersWorkbench)
                .Register();

            // cloud in a bottle
            Recipe
                .Create(ItemID.CloudinaBottle)
                .AddIngredient(ItemID.Cloud, 5)
                .AddIngredient(ItemID.Feather, 5)
                .AddIngredient(ItemID.Bottle, 1)
                .AddIngredient(ItemID.FallenStar, 3)
                .AddTile(TileID.TinkerersWorkbench)
                .Register();

            // dunerider boots
            Recipe
                .Create(ItemID.SandBoots)
                .AddIngredient(ItemID.SwiftnessPotion, 3)
                .AddIngredient(ItemID.Silk, 10)
                .AddIngredient(ItemID.FossilOre, 5)
                .AddIngredient<AridChitin>(2)
                .AddTile(TileID.Loom)
                .Register();

            // flipper
            Recipe
                .Create(ItemID.Flipper)
                .AddIngredient(ItemID.GillsPotion, 2)
                .AddIngredient(ItemID.ShoeSpikes, 1)
                .AddTile(TileID.TinkerersWorkbench)
                .Register();

            // flurry boots
            Recipe
                .Create(ItemID.FlurryBoots)
                .AddIngredient(ItemID.SwiftnessPotion, 3)
                .AddIngredient(ItemID.Silk, 10)
                .AddIngredient(ItemID.Shiverthorn, 3)
                .AddIngredient<FrostwornScraps>(3)
                .AddTile(TileID.Loom)
                .Register();

            // flying carpet
            Recipe
                .Create(ItemID.FlyingCarpet)
                .AddIngredient(ItemID.Silk, 15)
                .AddIngredient(ItemID.Amber, 5)
                .AddIngredient(ItemID.FallenStar, 3)
                .AddIngredient(ItemID.Feather, 5)
                .AddIngredient<AridChitin>(3)
                .AddTile(TileID.Loom)
                .Register();

            // hermes boots
            Recipe
                .Create(ItemID.HermesBoots)
                .AddIngredient(ItemID.SwiftnessPotion, 3)
                .AddIngredient(ItemID.Silk, 10)
                .AddTile(TileID.Loom)
                .Register();

            // ice skates
            Recipe
                .Create(ItemID.IceSkates)
                .AddIngredient(ItemID.Shiverthorn, 3)
                .AddRecipeGroup(RecipeGroupSystem.GoldOrPlatinum, 3)
                .AddIngredient(ItemID.Silk, 5)
                .AddIngredient<FrostwornScraps>(3)
                .AddTile(TileID.TinkerersWorkbench)
                .Register();

            // lava charm
            Recipe
                .Create(ItemID.LavaCharm)
                .AddIngredient(ItemID.BandofRegeneration, 1)
                .AddIngredient(ItemID.Obsidian, 5)
                .AddIngredient(ItemID.LavaBucket, 1)
                .AddIngredient(ItemID.FallenStar, 3)
                .AddIngredient<InfernalDetritus>(3)
                .AddTile(TileID.Anvils)
                .Register();

            // lucky horseshoe
            Recipe
                .Create(ItemID.LuckyHorseshoe)
                .AddRecipeGroup(RecipeGroupSystem.GoldOrPlatinum, 5)
                .AddIngredient(ItemID.Feather, 5)
                .AddIngredient(ItemID.Cloud, 5)
                .AddTile(TileID.Anvils)
                .Register();

            // moon charm
            Recipe
                .Create(ItemID.MoonCharm)
                .AddIngredient(ItemID.DarkShard, 2)
                .AddRecipeGroup(RecipeGroupSystem.SilverOrTungsten, 5);

            // neptunes shell
            Recipe
                .Create(ItemID.NeptunesShell)
                .AddIngredient(ItemID.GillsPotion, 3)
                .AddIngredient(ItemID.ShellPileBlock, 15)
                .AddIngredient(ItemID.SoulofFright, 3)
                .AddTile(TileID.CrystalBall)
                .Register();

            // sandstorm in a bottle
            Recipe
                .Create(ItemID.SandstorminaBottle)
                .AddIngredient(ItemID.FossilOre, 5)
                .AddIngredient(ItemID.Feather, 5)
                .AddIngredient(ItemID.Bottle, 1)
                .AddIngredient(ItemID.FallenStar, 3)
                .AddIngredient(ItemID.AntlionMandible, 3)
                .AddTile(TileID.TinkerersWorkbench)
                .Register();

            // shiny red balloon
            Recipe
                .Create(ItemID.ShinyRedBalloon)
                .AddIngredient(ItemID.WhiteString, 1)
                .AddIngredient(ItemID.PinkGel, 15)
                .AddTile(TileID.Solidifier)
                .Register();

            // tsunami in a bottle
            Recipe
                .Create(ItemID.TsunamiInABottle)
                .AddIngredient(ItemID.WaterBucket, 5)
                .AddIngredient(ItemID.Feather, 5)
                .AddIngredient(ItemID.Bottle, 1)
                .AddIngredient(ItemID.FallenStar, 3)
                .AddTile(TileID.TinkerersWorkbench)
                .Register();

            // fledgling wings
            Recipe
                .Create(ItemID.CreativeWings)
                .AddIngredient(ItemID.Feather, 20)
                .AddIngredient(ItemID.FallenStar, 10)
                .AddTile(TileID.SkyMill)
                .Register();

            // fin wings
            Recipe
                .Create(ItemID.FinWings)
                .AddIngredient(ItemID.Bass, 10)
                .AddIngredient(ItemID.SoulofFlight, 15)
                .AddTile(TileID.MythrilAnvil)
                .Register();

            // fire wings (fire feather)
            Recipe
                .Create(ItemID.FireFeather)
                .AddIngredient(ItemID.FlaskofFire, 2)
                .AddIngredient(ItemID.Feather, 10)
                .AddIngredient<InfernalDetritus>(3)
                .AddTile(TileID.MythrilAnvil)
                .Register();

            // bat wings (broken bat wing)
            Recipe
                .Create(ItemID.BrokenBatWing)
                .AddIngredient(ItemID.BatBat, 1)
                .AddIngredient(ItemID.SoulofFright, 3)
                .AddTile(TileID.MythrilAnvil)
                .Register();

            // bee wings (tattered bee wing)
            Recipe
                .Create(ItemID.TatteredBeeWing)
                .AddIngredient(ItemID.Stinger, 5)
                .AddIngredient(ItemID.Silk, 10)
                .AddIngredient(ItemID.SoulofLight, 3)
                .AddIngredient<OvergrownMush>(3)
                .AddTile(TileID.Loom)
                .AddCondition(Condition.DownedMechBossAny)
                .Register();

            // butterfly wings (butterfly dust)
            Recipe
                .Create(ItemID.ButterflyDust)
                .AddIngredient(ItemID.PixieDust, 10)
                .AddIngredient(ItemID.SoulofLight, 5)
                .AddIngredient(ItemID.JungleSpores, 10)
                .AddTile(TileID.Bottles)
                .Register();

            // harpy wings (giant harpy feather)
            Recipe
                .Create(ItemID.GiantHarpyFeather)
                .AddIngredient(ItemID.Feather, 25)
                .AddTile(TileID.Solidifier)
                .Register();

            // bone wings (bone feather)
            Recipe
                .Create(ItemID.BoneFeather)
                .AddIngredient(ItemID.GiantHarpyFeather)
                .AddIngredient(ItemID.Bone, 25)
                .AddIngredient<BoneShards>(5)
                .AddTile(TileID.MythrilAnvil)
                .AddCondition(Condition.DownedPlantera)
                .Register();

            // mothron wings
            Recipe
                .Create(ItemID.MothronWings)
                .AddIngredient(ItemID.Silk, 20)
                .AddIngredient(ItemID.LunarTabletFragment, 5)
                .AddIngredient(ItemID.SoulofFlight, 20)
                .AddTile(TileID.MythrilAnvil)
                .Register();

            //// informational

            // depth meter
            Recipe
                .Create(ItemID.DepthMeter)
                .AddIngredient(ItemID.Chain, 5)
                .AddIngredient(ItemID.Wire, 10)
                .AddIngredient(ItemID.Glass, 5)
                .AddIngredient(ItemID.Obsidian, 5)
                .AddIngredient<BoneShards>(5)
                .AddRecipeGroup(RecipeGroupID.IronBar, 10)
                .AddTile(TileID.Anvils)
                .Register();

            // compass
            Recipe
                .Create(ItemID.Compass)
                .AddIngredient(ItemID.Chain, 5)
                .AddIngredient(ItemID.Wire, 10)
                .AddIngredient(ItemID.Glass, 5)
                .AddRecipeGroup(RecipeGroupID.IronBar, 10)
                .AddRecipeGroup(RecipeGroupSystem.CopperOrTin, 5)
                .AddIngredient<BoneShards>(5)
                .AddTile(TileID.Anvils)
                .Register();

            // lifeform analyzer
            Recipe
                .Create(ItemID.LifeformAnalyzer)
                .AddIngredient(ItemID.Chain, 5)
                .AddIngredient(ItemID.Wire, 10)
                .AddIngredient(ItemID.Book, 2)
                .AddRecipeGroup(RecipeGroupID.IronBar, 10)
                .AddIngredient(ItemID.GoldCoin, 1)
                .AddTile(TileID.Anvils)
                .Register();

            // tally counter
            Recipe
                .Create(ItemID.TallyCounter)
                .AddIngredient(ItemID.Chain, 5)
                .AddIngredient(ItemID.Wire, 10)
                .AddRecipeGroup(RecipeGroupID.IronBar, 10)
                .AddIngredient(ItemID.Bone, 5)
                .AddTile(TileID.Anvils)
                .Register();

            //// metal detector
            //Recipe
            //    .Create(ItemID.MetalDetector)
            //    .AddIngredient(ItemID.Chain, 5)
            //    .AddIngredient(ItemID.Wire, 10)
            //    .AddRecipeGroup(RecipeGroupID.IronBar, 10)
            //    .AddIngredient(ItemID.LifeCrystal, 1)
            //    .AddTile(TileID.Anvils)
            //    .Register();

            // stopwatch
            Recipe
                .Create(ItemID.Stopwatch)
                .AddIngredient(ItemID.Chain, 5)
                .AddIngredient(ItemID.Wire, 10)
                .AddRecipeGroup(RecipeGroupID.IronBar, 10)
                .AddIngredient(ItemID.PlatinumWatch, 1)
                .AddIngredient(ItemID.SwiftnessPotion, 1)
                .AddTile(TileID.Anvils)
                .Register();

            Recipe
                .Create(ItemID.Stopwatch)
                .AddIngredient(ItemID.Chain, 5)
                .AddIngredient(ItemID.Wire, 10)
                .AddRecipeGroup(RecipeGroupID.IronBar, 10)
                .AddIngredient(ItemID.GoldWatch, 1)
                .AddIngredient(ItemID.SwiftnessPotion, 1)
                .AddTile(TileID.Anvils)
                .Register();

            // dps meter
            Recipe
                .Create(ItemID.DPSMeter)
                .AddIngredient(ItemID.Chain, 5)
                .AddIngredient(ItemID.Wire, 10)
                .AddRecipeGroup(RecipeGroupID.IronBar, 10)
                .AddIngredient(ItemID.SharkToothNecklace, 1)
                .AddTile(TileID.Anvils)
                .Register();

            // fishermans pocket guide
            Recipe
                .Create(ItemID.FishermansGuide)
                .AddIngredient(ItemID.Book, 1)
                .AddIngredient(ItemID.JourneymanBait, 5)
                .AddIngredient(ItemID.PlatinumWatch, 1)
                .AddTile(TileID.Bookcases)
                .Register();

            Recipe
                .Create(ItemID.FishermansGuide)
                .AddIngredient(ItemID.Book, 1)
                .AddIngredient(ItemID.JourneymanBait, 5)
                .AddIngredient(ItemID.GoldWatch, 1)
                .AddTile(TileID.Bookcases)
                .Register();

            // weather radio
            Recipe
                .Create(ItemID.WeatherRadio)
                .AddIngredient(ItemID.Chain, 5)
                .AddIngredient(ItemID.Wire, 10)
                .AddRecipeGroup(RecipeGroupID.IronBar, 10)
                .AddIngredient(ItemID.WaterBucket, 3)
                .AddTile(TileID.Anvils)
                .Register();

            // sextant
            Recipe
                .Create(ItemID.Sextant)
                .AddIngredient(ItemID.Lens, 2)
                .AddIngredient(ItemID.Glass, 4)
                .AddRecipeGroup(RecipeGroupSystem.GoldOrPlatinum, 10)
                .AddIngredient(ItemID.FallenStar, 2)
                .AddTile(TileID.Anvils)
                .Register();

            //// health and mana

            // band of regeneration
            Recipe
                .Create(ItemID.BandofRegeneration)
                .AddIngredient(ItemID.Shackle, 1)
                .AddIngredient(ItemID.LifeCrystal, 2)
                .AddIngredient(ItemID.HealingPotion, 1);

            // band of starpower
            Recipe
                .Create(ItemID.BandofStarpower)
                .AddIngredient(ItemID.Shackle, 1)
                .AddIngredient(ItemID.ManaCrystal, 2)
                .AddIngredient(ItemID.ManaPotion, 1);

            // celestial magnet
            Recipe
                .Create(ItemID.CelestialMagnet)
                .AddIngredient(ItemID.ManaCrystal, 2)
                .AddRecipeGroup(RecipeGroupID.IronBar, 10)
                .AddTile(TileID.Anvils)
                .Register();

            // nature's gift
            Recipe
                .Create(ItemID.NaturesGift)
                .AddIngredient(ItemID.Moonglow, 3)
                .AddIngredient(ItemID.ManaCrystal, 1)
                .AddIngredient<OvergrownMush>(5)
                .AddCondition(Condition.TimeNight)
                .Register();

            Recipe
                .Create(ItemID.NaturesGift)
                .AddIngredient(ItemID.JungleRose, 1)
                .AddIngredient(ItemID.ManaCrystal, 1)
                .AddTile(TileID.Bottles)
                .Register();

            //// combat

            // cobalt shield
            Recipe
                .Create(ItemID.CobaltShield)
                .AddRecipeGroup(RecipeGroupSystem.PalladiumOrCobalt, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();

            // feral claws
            Recipe
                .Create(ItemID.FeralClaws)
                .AddIngredient(ItemID.ClimbingClaws, 1)
                .AddIngredient(ItemID.JungleSpores, 12)
                .AddIngredient(ItemID.Stinger, 3)
                .AddIngredient(ItemID.Vine, 1)
                .AddIngredient<OvergrownMush>(3)
                .AddTile(TileID.Anvils)
                .Register();

            // frozen turtle shell
            Recipe
                .Create(ItemID.FrozenTurtleShell)
                .AddIngredient(ItemID.TurtleShell, 1)
                .AddIngredient(ItemID.FrostCore, 1)
                .AddIngredient<FrostwornScraps>(7)
                .AddTile(TileID.IceMachine)
                .Register();

            // magic quiver
            Recipe
                .Create(ItemID.MagicQuiver)
                .AddIngredient(ItemID.WoodenArrow, 99)
                .AddIngredient(ItemID.SoulofLight, 5)
                .AddIngredient(ItemID.SoulofNight, 5)
                .AddIngredient(ItemID.Silk, 10)
                .AddTile(TileID.CrystalBall)
                .Register();

            // magma stone
            Recipe
                .Create(ItemID.MagmaStone)
                .AddIngredient(ItemID.HellstoneBar, 10)
                .AddIngredient<InfernalDetritus>(7)
                .AddTile(TileID.Hellforge)
                .Register();

            // obsidian rose
            Recipe
                .Create(ItemID.ObsidianRose)
                .AddIngredient(ItemID.JungleRose)
                .AddIngredient(ItemID.Hellstone, 5)
                .AddIngredient(ItemID.Obsidian, 5)
                .AddIngredient<InfernalDetritus>(5)
                .AddTile(TileID.Hellforge)
                .Register();

            // shackle
            Recipe
                .Create(ItemID.Shackle)
                .AddRecipeGroup(RecipeGroupID.IronBar, 3)
                .AddIngredient(ItemID.Chain, 2)
                .AddTile(TileID.Anvils)
                .Register();

            //// debuff immunity

            // adhesive bandage
            Recipe
                .Create(ItemID.AdhesiveBandage)
                .AddIngredient(ItemID.Leather, 10)
                .AddTile(TileID.Loom)
                .Register();

            // armor polish
            Recipe
                .Create(ItemID.ArmorPolish)
                .AddIngredient<BoneShards>(5)
                .AddRecipeGroup(RecipeGroupID.IronBar, 5)
                .AddTile(TileID.Anvils)
                .Register();

            // bezoar
            Recipe
                .Create(ItemID.Bezoar)
                .AddIngredient<OvergrownMush>(5)
                .AddIngredient(ItemID.Stinger, 3)
                .AddIngredient(ItemID.JungleSpores, 12)
                .AddTile(TileID.Anvils)
                .Register();

            // blindfold
            Recipe
                .Create(ItemID.Blindfold)
                .AddIngredient(ItemID.Leather, 12)
                .AddTile(TileID.Loom)
                .Register();

            // fast clock
            Recipe
                .Create(ItemID.FastClock)
                .AddIngredient(ItemID.PlatinumWatch, 1)
                .AddIngredient(ItemID.PixieDust, 5)
                .AddIngredient(ItemID.SoulofLight, 3)
                .AddTile(TileID.MythrilAnvil)
                .Register();

            // megaphone
            Recipe
                .Create(ItemID.Megaphone)
                .AddIngredient(ItemID.MusicBox, 1)
                .AddIngredient(ItemID.Bell, 1)
                .AddIngredient(ItemID.PixieDust)
                .AddTile(TileID.MythrilAnvil)
                .Register();

            // nazar
            Recipe
                .Create(ItemID.Nazar)
                .AddIngredient(ItemID.Sapphire, 3)
                .AddIngredient(ItemID.Bone, 10)
                .AddIngredient(ItemID.Silk, 5)
                .AddTile(TileID.TinkerersWorkbench)
                .Register();

            // vitamins
            Recipe
                .Create(ItemID.Vitamins)
                .AddRecipeGroup(RecipeGroupSystem.Herbs, 10)
                .AddRecipeGroup(RecipeGroupID.IronBar, 5)
                .AddIngredient<OvergrownMush>(5)
                .AddTile(TileID.Bottles)
                .Register();

            // trifold map
            Recipe
                .Create(ItemID.TrifoldMap)
                .AddIngredient(ItemID.BambooBlock, 15)
                .AddIngredient(ItemID.Compass, 1)
                .AddIngredient(ItemID.SoulofLight, 5)
                .AddTile(TileID.Loom)
                .Register();

            // hand warmer
            Recipe
                .Create(ItemID.HandWarmer)
                .AddIngredient<FrostwornScraps>(3)
                .AddIngredient(ItemID.Silk, 15)
                .AddTile(TileID.Loom)
                .Register();

            // pocket mirror
            Recipe
                .Create(ItemID.PocketMirror)
                .AddIngredient(ItemID.MagicMirror, 1)
                .AddRecipeGroup(RecipeGroupSystem.GoldOrPlatinum, 10)
                .Register();

            //// construction

            // toolbox
            Recipe
                .Create(ItemID.Toolbox)
                .AddIngredient(ItemID.Toolbelt, 1)
                .AddTile(TileID.TinkerersWorkbench)
                .Register();

            // paint sprayer
            Recipe
                .Create(ItemID.PaintSprayer)
                .AddIngredient(ItemID.PaintRoller, 1)
                .AddIngredient(ItemID.Paintbrush, 1)
                .AddIngredient(ItemID.WhitePaint, 50)
                .AddTile(TileID.TinkerersWorkbench)
                .Register();

            // extendo grip
            Recipe
                .Create(ItemID.ExtendoGrip)
                .AddRecipeGroup(RecipeGroupSystem.GoldOrPlatinum, 12)
                .AddIngredient(ItemID.Shackle, 1)
                .AddTile(TileID.TinkerersWorkbench)
                .Register();

            // portable cement mixer
            Recipe
                .Create(ItemID.PortableCementMixer)
                .AddIngredient(ItemID.StoneBlock, 20)
                .AddRecipeGroup(RecipeGroupID.IronBar, 5)
                .AddIngredient(ItemID.Wire, 5)
                .AddTile(TileID.Anvils)
                .Register();

            // brick layer
            Recipe
                .Create(ItemID.BrickLayer)
                .AddRecipeGroup(RecipeGroupSystem.GoldOrPlatinum, 12)
                .AddIngredient(ItemID.RedBrick, 10)
                .AddTile(TileID.Anvils)
                .Register();

            // presserator
            Recipe
                .Create(ItemID.ActuationAccessory)
                .AddIngredient(ItemID.Wire, 10)
                .AddIngredient(ItemID.Actuator, 10)
                .AddRecipeGroup(RecipeGroupID.IronBar, 5)
                .AddIngredient(ItemID.Wrench, 1)
                .AddTile(TileID.Anvils)
                .Register();

            // ancient chisel
            Recipe
                .Create(ItemID.AncientChisel)
                .AddIngredient(ItemID.StoneBlock, 20)
                .AddIngredient(ItemID.Sandstone, 10)
                .AddIngredient(ItemID.FossilOre, 5)
                .AddRecipeGroup(RecipeGroupID.IronBar, 5)
                .AddTile(TileID.Anvils)
                .Register();

            //// fishing

            // lavaproof fishing hook
            Recipe
                .Create(ItemID.LavaFishingHook)
                .AddRecipeGroup(RecipeGroupSystem.FishingBobber, 1)
                .AddIngredient(ItemID.HellstoneBar, 5)
                .AddIngredient<InfernalDetritus>(3)
                .AddTile(TileID.Anvils)
                .Register();

            // fishing bobber
            Recipe
                .Create(ItemID.FishingBobber)
                .AddRecipeGroup(RecipeGroupID.Wood, 10)
                .AddIngredient(ItemID.WhitePearl, 3)
                .AddRecipeGroup(RecipeGroupID.IronBar, 5)
                .AddTile(TileID.Anvils)
                .Register();

            //// TODO:
            // fishing(?), yoyos, misc, vanity, music boxes
        }
    }
}
