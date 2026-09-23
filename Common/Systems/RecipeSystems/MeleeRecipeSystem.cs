using OddModName.Common.Configs;
using OddModName.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Common.Systems.RecipeSystems
{
    public class MeleeRecipeSystem : ModSystem
    {
        public override void AddRecipes()
        {
            var config = ModContent.GetInstance<OddModServerConfig>();

            if (!config.QoL.EnableExtraRecipes)
                return;

            ////// weapons
            //// melee

            // bat bat
            Recipe
                .Create(ItemID.BatBat)
                .AddRecipeGroup(RecipeGroupSystem.RottenChunkOrVertebrae, 5)
                .AddIngredient(ItemID.Flymeal, 1)
                .AddIngredient(ItemID.LesserHealingPotion, 1)
                .AddTile(TileID.Anvils)
                .Register();

            // katana
            Recipe
                .Create(ItemID.Katana)
                .AddRecipeGroup(RecipeGroupSystem.GoldOrPlatinum, 10)
                .AddIngredient(ItemID.WoodenSword, 1)
                .AddTile(TileID.Anvils)
                .Register();

            // bone sword
            Recipe
                .Create(ItemID.BoneSword)
                .AddIngredient<BoneShards>(15)
                .AddIngredient(ItemID.WoodenSword, 1)
                .AddTile(TileID.Anvils)
                .AddCondition(Condition.InGraveyard)
                .Register();

            // stylish scissors
            Recipe
                .Create(ItemID.StylistKilLaKillScissorsIWish)
                .AddRecipeGroup(RecipeGroupSystem.GoldOrPlatinum, 10)
                .AddIngredient(ItemID.Silk, 5)
                .AddIngredient(ItemID.HairDyeRemover, 1)
                .AddTile(TileID.Anvils)
                .Register();

            // mandible blade
            Recipe
                .Create(ItemID.AntlionClaw)
                .AddIngredient(ItemID.AntlionMandible, 7)
                .AddIngredient(ItemID.DesertFossil, 3)
                .AddIngredient<AridChitin>(5)
                .AddTile(TileID.Anvils)
                .Register();

            // zombie arm
            Recipe
                .Create(ItemID.ZombieArm)
                .AddRecipeGroup(RecipeGroupSystem.RottenChunkOrVertebrae, 5)
                .AddIngredient(ItemID.Shackle, 1)
                .AddTile(TileID.Anvils)
                .Register();

            // exotic scimitar
            Recipe
                .Create(ItemID.DyeTradersScimitar)
                .AddRecipeGroup(RecipeGroupSystem.GoldOrPlatinum, 10)
                .AddIngredient(ItemID.Silk, 5)
                .AddTile(TileID.Anvils)
                .Register();

            // starfury
            Recipe
                .Create(ItemID.Starfury)
                .AddIngredient(ItemID.ManaCrystal, 3)
                .AddRecipeGroup(RecipeGroupSystem.GoldOrPlatinum, 15)
                .AddIngredient(ItemID.CloudinaBottle, 1)
                .AddTile(TileID.SkyMill)
                .Register();

            // breathing reed
            Recipe
                .Create(ItemID.BreathingReed)
                .AddIngredient(ItemID.BambooBlock, 7)
                .AddIngredient(ItemID.GillsPotion, 1)
                .AddTile(TileID.Anvils)
                .Register();

            // classy cane
            Recipe
                .Create(ItemID.TaxCollectorsStickOfDoom)
                .AddRecipeGroup(RecipeGroupSystem.GoldOrPlatinum, 10)
                .AddIngredient(ItemID.GoldCoin, 2)
                .AddIngredient(ItemID.PurificationPowder, 5)
                .AddTile(TileID.MythrilAnvil)
                .Register();

            // waffle's iron
            Recipe
                .Create(ItemID.WaffleIron)
                .AddRecipeGroup(RecipeGroupSystem.AdamantiteOrTitanium, 15)
                .AddRecipeGroup(RecipeGroupID.Wood, 5)
                .AddIngredient(ItemID.FlaskofFire, 1)
                .AddTile(TileID.MythrilAnvil)
                .AddCondition(Condition.DownedMechBossAny)
                .Register();

            // wooden boomerang
            Recipe
                .Create(ItemID.WoodenBoomerang)
                .AddRecipeGroup(RecipeGroupID.Wood, 15)
                .AddTile(TileID.WorkBenches)
                .Register();

            // ice blade
            Recipe
                .Create(ItemID.IceBlade)
                .AddIngredient<FrostwornScraps>(5)
                .AddIngredient(ItemID.IceBlock, 25)
                .AddIngredient(ItemID.WoodenSword, 1)
                .AddTile(TileID.IceMachine)
                .Register();

            // enchanted sword
            Recipe
                .Create(ItemID.EnchantedSword)
                .AddRecipeGroup(RecipeGroupSystem.GoldOrPlatinum, 10)
                .AddIngredient(ItemID.FallenStar, 5)
                .AddIngredient(ItemID.Diamond, 5)
                .AddTile(TileID.WorkBenches)
                .AddCondition(Condition.DownedEyeOfCthulhu)
                .Register();

            // terragrim
            Recipe
                .Create(ItemID.Terragrim)
                .AddRecipeGroup(RecipeGroupSystem.GoldOrPlatinum, 10)
                .AddIngredient(ItemID.FallenStar, 10)
                .AddIngredient(ItemID.Diamond, 10)
                .AddTile(TileID.WorkBenches)
                .AddCondition(Condition.DownedEyeOfCthulhu)
                .Register();

            // tentacle spike
            Recipe
                .Create(ItemID.TentacleSpike)
                .AddRecipeGroup(RecipeGroupSystem.RottenChunkOrVertebrae, 7)
                .AddIngredient(ItemID.Stinger, 2)
                .AddTile(TileID.DemonAltar)
                .Register();

            // ice sickle
            Recipe
                .Create(ItemID.IceSickle)
                .AddIngredient(ItemID.IceBlock, 20)
                .AddIngredient(ItemID.IceBlade, 1)
                .AddIngredient<FrostwornScraps>(10)
                .AddIngredient(ItemID.SoulofLight, 5)
                .AddIngredient(ItemID.CrystalShard, 15)
                .AddTile(TileID.MythrilAnvil)
                .Register();

            // ham bat
            Recipe
                .Create(ItemID.HamBat)
                .AddRecipeGroup(RecipeGroupSystem.RottenChunkOrVertebrae, 12)
                .AddIngredient(ItemID.Bone, 10)
                .AddIngredient(ItemID.SoulofNight, 5)
                .AddIngredient(ItemID.PiggyBank, 1)
                .AddTile(TileID.MythrilAnvil)
                .Register();

            // bladetongue
            Recipe
                .Create(ItemID.Bladetongue)
                .AddIngredient(ItemID.Vertebrae, 15)
                .AddIngredient(ItemID.FlaskofIchor, 2)
                .AddIngredient(ItemID.SoulofNight, 5)
                .AddTile(TileID.DemonAltar)
                .Register();

            // beam sword
            Recipe
                .Create(ItemID.BeamSword)
                .AddIngredient(ItemID.Bone, 20)
                .AddIngredient<BoneShards>(6)
                .AddIngredient(ItemID.SoulofLight, 5)
                .AddIngredient(ItemID.CrystalShard, 5)
                .AddTile(TileID.MythrilAnvil)
                .Register();

            // rally
            Recipe
                .Create(ItemID.Rally)
                .AddRecipeGroup(RecipeGroupID.IronBar, 5)
                .AddIngredient(ItemID.WhiteString, 1)
                .AddTile(TileID.Anvils)
                .Register();

            // cascade
            Recipe
                .Create(ItemID.Cascade)
                .AddIngredient(ItemID.HellstoneBar, 7)
                .AddIngredient<InfernalDetritus>(12)
                .AddIngredient(ItemID.WhiteString, 1)
                .AddTile(TileID.Anvils)
                .Register();

            // hel-fire
            Recipe
                .Create(ItemID.HelFire)
                .AddIngredient(ItemID.HellstoneBar, 15)
                .AddIngredient(ItemID.SoulofNight, 5)
                .AddIngredient<InfernalDetritus>(12)
                .AddIngredient(ItemID.WhiteString, 1)
                .AddTile(TileID.MythrilAnvil)
                .Register();

            Recipe
                .Create(ItemID.HelFire)
                .AddIngredient(ItemID.Cascade, 1)
                .AddIngredient(ItemID.SoulofNight, 5)
                .AddTile(TileID.MythrilAnvil)
                .Register();

            // amarok
            Recipe
                .Create(ItemID.Amarok)
                .AddIngredient(ItemID.IceBlock, 20)
                .AddIngredient(ItemID.SoulofNight, 10)
                .AddIngredient(ItemID.FrostCore, 1)
                .AddIngredient(ItemID.WhiteString, 1)
                .AddIngredient<FrostwornScraps>(12)
                .AddTile(TileID.MythrilAnvil)
                .Register();

            // yelets
            Recipe
                .Create(ItemID.Yelets)
                .AddIngredient(ItemID.HallowedBar, 10)
                .AddIngredient(ItemID.JungleSpores, 10)
                .AddIngredient(ItemID.Vine, 3)
                .AddIngredient<OvergrownMush>(7)
                .AddTile(TileID.MythrilAnvil)
                .Register();

            // spear
            Recipe
                .Create(ItemID.Spear)
                .AddRecipeGroup(RecipeGroupSystem.CopperOrTin, 5)
                .AddIngredient(ItemID.Wood, 10)
                .AddTile(TileID.Anvils)
                .Register();

            // trident
            Recipe
                .Create(ItemID.Trident)
                .AddIngredient(ItemID.Spear, 1)
                .AddRecipeGroup(RecipeGroupSystem.GoldOrPlatinum, 5)
                .AddIngredient(ItemID.Coral, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();

            // storm spear
            Recipe
                .Create(ItemID.ThunderSpear)
                .AddIngredient(ItemID.FossilOre, 10)
                .AddIngredient(ItemID.Amber, 5)
                .AddIngredient(ItemID.FallenStar, 3)
                .AddTile(TileID.Anvils)
                .Register();

            // obsidian swordfish
            Recipe
                .Create(ItemID.ObsidianSwordfish)
                .AddIngredient(ItemID.Obsidian, 20)
                .AddIngredient(ItemID.HellstoneBar, 5)
                .AddIngredient(ItemID.SoulofNight, 5)
                .AddIngredient(ItemID.Swordfish, 1)
                .AddTile(TileID.MythrilAnvil)
                .Register();

            Recipe
                .Create(ItemID.ObsidianSwordfish)
                .AddIngredient(ItemID.Obsidian, 20)
                .AddIngredient(ItemID.HellstoneBar, 5)
                .AddIngredient(ItemID.SoulofNight, 5)
                .AddIngredient(ItemID.Obsidifish, 1)
                .AddTile(TileID.MythrilAnvil)
                .Register();

            // wooden boomerang
            Recipe
                .Create(ItemID.WoodenBoomerang)
                .AddRecipeGroup(RecipeGroupID.Wood, 15)
                .AddTile(TileID.WorkBenches)
                .Register();

            // sergeant united shield
            Recipe
                .Create(ItemID.BouncingShield)
                .AddRecipeGroup(RecipeGroupID.IronBar, 10)
                .AddIngredient(ItemID.SoulofLight, 5)
                .AddIngredient(ItemID.SoulofNight, 5)
                .AddTile(TileID.MythrilAnvil)
                .AddCondition(Condition.DownedMechBossAny)
                .Register();

            // mace
            Recipe
                .Create(ItemID.Mace)
                .AddRecipeGroup(RecipeGroupID.IronBar, 5)
                .AddIngredient(ItemID.Chain, 3)
                .AddIngredient(ItemID.Wood, 5)
                .AddTile(TileID.Anvils)
                .Register();

            // chain knife
            Recipe
                .Create(ItemID.ChainKnife)
                .AddRecipeGroup(RecipeGroupID.IronBar, 3)
                .AddIngredient(ItemID.Chain, 2)
                .AddTile(TileID.Anvils)
                .Register();

            // falcon blade
            Recipe
                .Create(ItemID.FalconBlade)
                .AddRecipeGroup(RecipeGroupSystem.SilverOrTungsten, 12)
                .AddRecipeGroup(RecipeGroupID.Wood, 7)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
