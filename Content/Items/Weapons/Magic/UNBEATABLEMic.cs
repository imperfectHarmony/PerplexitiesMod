using Microsoft.Xna.Framework;
using OddModName.Common.Systems.RecipeSystems;
using OddModName.Content.Projectiles;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Content.Items.Weapons.Magic
{
    // HOLY SHIT ITS... ITS YOU! ITS JANE UNBEATABLE?!!!
    public class UNBEATABLEMic : ModItem
    {
        private int placementCounter;

        public override void SetStaticDefaults()
        {
            CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
        }

        public override void SetDefaults()
        {
            Item.width = 72;
            Item.height = 72;
            Item.value = Item.sellPrice(0, 50, 0, 0);
            Item.rare = ItemRarityID.Lime;

            Item.useTime = 14;
            Item.useAnimation = 14;
            Item.autoReuse = true;
            Item.useStyle = ItemUseStyleID.Swing;

            Item.knockBack = 9;
            Item.damage = 57;
            Item.DamageType = DamageClass.Magic;
            Item.noMelee = true;
            Item.noUseGraphic = true;

            Item.shoot = ModContent.ProjectileType<UNBEATABLEMicProjectile>();
            Item.shootSpeed = 14f;
            Item.mana = 15;
            Item.knockBack = 3;
        }

        public override bool Shoot(
            Player player,
            EntitySource_ItemUse_WithAmmo source,
            Vector2 position,
            Vector2 velocity,
            int type,
            int damage,
            float knockback
        )
        {
            if (player.altFunctionUse == 2)
            {
                SoundEngine.PlaySound(
                    SoundID.Item8 with
                    {
                        Pitch = Main.rand.NextFloat(-0.15f, 0.15f),
                    }
                );

                RecallMicrophones(player);
                return false;
            }

            if (player.ownedProjectileCounts[type] >= 3)
            {
                RecallOldestMicrophone(player);
            }

            placementCounter++;

            Projectile.NewProjectile(
                source,
                position,
                velocity,
                type,
                damage,
                knockback,
                player.whoAmI,
                placementCounter
            );

            SoundEngine.PlaySound(SoundID.Item7);

            return false;
        }

        public override bool CanUseItem(Player player)
        {
            if (player.altFunctionUse == 2)
            {
                return player.ownedProjectileCounts[
                        ModContent.ProjectileType<UNBEATABLEMicProjectile>()
                    ] > 0;
            }

            return true;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddRecipeGroup(RecipeGroupSystem.AdamantiteOrTitanium, 18);
            recipe.AddIngredient(ItemID.SoulofFright, 5);
            recipe.AddIngredient(ItemID.DrumSet, 1);
            recipe.AddIngredient(ItemID.MusicBox, 1);
            recipe.AddCondition(Condition.NearShimmer);
            recipe.Register();
        }

        public override bool AltFunctionUse(Player player)
        {
            return true;
        }

        private void RecallMicrophones(Player player)
        {
            int micType = ModContent.ProjectileType<UNBEATABLEMicProjectile>();

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile projectile = Main.projectile[i];

                if (!projectile.active)
                    continue;

                if (projectile.owner != player.whoAmI)
                    continue;

                if (projectile.type != micType)
                    continue;

                if (projectile.ModProjectile is UNBEATABLEMicProjectile mic)
                {
                    mic.StartRecall();
                }
            }
        }

        private void RecallOldestMicrophone(Player player)
        {
            int micType = ModContent.ProjectileType<UNBEATABLEMicProjectile>();

            UNBEATABLEMicProjectile oldest = null;
            int oldestCounter = int.MaxValue;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile projectile = Main.projectile[i];

                if (!projectile.active)
                    continue;

                if (projectile.owner != player.whoAmI)
                    continue;

                if (projectile.type != micType)
                    continue;

                if (projectile.ModProjectile is not UNBEATABLEMicProjectile mic)
                    continue;

                if (mic.IsRecalling)
                    continue;

                int counter = (int)projectile.ai[0];

                if (counter < oldestCounter)
                {
                    oldestCounter = counter;
                    oldest = mic;
                }
            }

            if (oldest != null)
            {
                oldest.StartRecall();
            }
        }
    }
}
