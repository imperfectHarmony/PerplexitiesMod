using OddModName.Common.Configs;
using OddModName.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Common.Systems.RecipeSystems
{
    public class MagicRecipeSystem : ModSystem
    {
        public override void AddRecipes()
        {
            var config = ModContent.GetInstance<OddModServerConfig>();

            if (!config.QoL.EnableExtraRecipes)
                return;
            ////// weapons
            //// magic

            // thunder zapper
            Recipe
                .Create(ItemID.ThunderStaff)
                .AddIngredient(ItemID.FossilOre, 7)
                .AddIngredient(ItemID.Amber, 8)
                .AddIngredient(ItemID.FallenStar, 3)
                .AddTile(TileID.Anvils)
                .Register();

            // vilethorn
            Recipe
                .Create(ItemID.Vilethorn)
                .AddIngredient(ItemID.DemoniteBar, 10)
                .AddIngredient(ItemID.RottenChunk, 5)
                .AddIngredient(ItemID.VilePowder, 5)
                .AddIngredient(ItemID.FallenStar, 3)
                .AddTile(TileID.Anvils)
                .AddCondition(Condition.DownedEyeOfCthulhu)
                .Register();

            // crimson rod
            Recipe
                .Create(ItemID.CrimsonRod)
                .AddIngredient(ItemID.CrimtaneBar, 10)
                .AddIngredient(ItemID.Vertebrae, 5)
                .AddIngredient(ItemID.ViciousPowder, 5)
                .AddIngredient(ItemID.FallenStar, 3)
                .AddTile(TileID.Anvils)
                .AddCondition(Condition.DownedEyeOfCthulhu)
                .Register();

            // frost staff
            Recipe
                .Create(ItemID.FrostStaff)
                .AddIngredient(ItemID.IceBlock, 20)
                .AddIngredient(ItemID.SoulofNight, 5)
                .AddIngredient<FrostwornScraps>(9)
                .AddIngredient(ItemID.FrostCore, 1)
                .AddTile(TileID.MythrilAnvil)
                .Register();

            // unholy trident
            Recipe
                .Create(ItemID.UnholyTrident)
                .AddIngredient(ItemID.SoulofNight, 10)
                .AddIngredient(ItemID.DiamondStaff, 1)
                .AddIngredient<InfernalDetritus>(5)
                .AddIngredient(ItemID.FallenStar, 3)
                .AddTile(TileID.MythrilAnvil)
                .Register();

            Recipe
                .Create(ItemID.UnholyTrident)
                .AddIngredient(ItemID.SoulofNight, 10)
                .AddIngredient(ItemID.RubyStaff, 1)
                .AddIngredient<InfernalDetritus>(5)
                .AddIngredient(ItemID.FallenStar, 3)
                .AddTile(TileID.MythrilAnvil)
                .Register();

            Recipe
                .Create(ItemID.UnholyTrident)
                .AddIngredient(ItemID.SoulofNight, 10)
                .AddIngredient(ItemID.AmberStaff, 1)
                .AddIngredient<InfernalDetritus>(5)
                .AddIngredient(ItemID.FallenStar, 3)
                .AddTile(TileID.MythrilAnvil)
                .Register();

            // poison staff
            Recipe
                .Create(ItemID.PoisonStaff)
                .AddIngredient(ItemID.Vilethorn, 1)
                .AddIngredient(ItemID.SpiderFang, 15)
                .AddIngredient(ItemID.SoulofNight, 5)
                .AddIngredient(ItemID.Stinger, 3)
                .AddTile(TileID.MythrilAnvil)
                .Register();

            // resonance scepter
            Recipe
                .Create(ItemID.PrincessWeapon)
                .AddIngredient(ItemID.SoulofLight, 10)
                .AddIngredient(ItemID.PrincessFish, 5)
                .AddIngredient(ItemID.CrystalSerpent, 1)
                .AddTile(TileID.CrystalBall)
                .AddCondition(Condition.DownedPlantera)
                .Register();

            // gray zapinator
            Recipe
                .Create(ItemID.ZapinatorGray)
                .AddIngredient(ItemID.SpaceGun, 1)
                .AddIngredient(ItemID.ManaCrystal, 3)
                .AddIngredient(ItemID.TallyCounter, 1)
                .Register();

            // orange zapinator
            Recipe
                .Create(ItemID.ZapinatorOrange)
                .AddIngredient(ItemID.ZapinatorGray, 1)
                .AddIngredient(ItemID.CrystalShard, 15)
                .AddIngredient(ItemID.SoulofLight, 5)
                .AddCondition(Condition.DownedMechBossAny)
                .Register();

            // water bolt
            Recipe
                .Create(ItemID.WaterBolt)
                .AddIngredient(ItemID.Book, 1)
                .AddIngredient(ItemID.WaterBucket, 1)
                .AddIngredient(ItemID.FallenStar, 3)
                .AddTile(TileID.Bookcases)
                .Register();

            // book of skulls
            Recipe
                .Create(ItemID.BookofSkulls)
                .AddIngredient(ItemID.Book, 1)
                .AddIngredient(ItemID.Bone, 50)
                .AddIngredient<BoneShards>(10)
                .AddIngredient(ItemID.FallenStar, 3)
                .AddTile(TileID.Bookcases)
                .Register();

            // demon scythe
            Recipe
                .Create(ItemID.DemonScythe)
                .AddIngredient(ItemID.Book, 1)
                .AddIngredient(ItemID.LavaBucket, 1)
                .AddIngredient(ItemID.HellstoneBar, 12)
                .AddIngredient<InfernalDetritus>(10)
                .AddIngredient(ItemID.Obsidian, 12)
                .AddTile(TileID.Bookcases)
                .Register();

            // medusa head
            Recipe
                .Create(ItemID.MedusaHead)
                .AddIngredient(ItemID.MarbleBlock, 100)
                .AddIngredient(ItemID.PocketMirror, 1)
                .AddIngredient(ItemID.SoulofNight, 15)
                .AddIngredient(ItemID.DarkShard)
                .AddTile(TileID.DemonAltar)
                .Register();

            // blood thorn
            Recipe
                .Create(ItemID.SharpTears)
                .AddIngredient(ItemID.BloodMoonStarter, 1)
                .AddIngredient(ItemID.ChumBucket, 3)
                .AddIngredient(ItemID.Vilethorn, 1)
                .AddRecipeGroup(RecipeGroupSystem.VilePowderOrViciousPowder, 5)
                .AddTile(TileID.CrystalBall)
                .AddCondition(Condition.Hardmode)
                .AddCondition(Condition.BloodMoon)
                .Register();
        }
    }
}
