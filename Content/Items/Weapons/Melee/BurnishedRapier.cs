using Microsoft.Xna.Framework;
using OddModName.Common.Systems.RecipeSystems;
using OddModName.Content.Items.Materials;
using OddModName.Content.Projectiles;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Content.Items.Weapons.Melee
{
    public class BurnishedRapier : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ItemsThatAllowRepeatedRightClick[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.damage = 42;
            Item.knockBack = 6f;
            Item.useStyle = ItemUseStyleID.Rapier;
            Item.useAnimation = 12;
            Item.useTime = 12;
            Item.width = 42;
            Item.height = 44;
            Item.UseSound = SoundID.Item1;
            //Item.DamageType = DamageClass.MeleeNoSpeed;
            Item.channel = true;
            Item.autoReuse = false;
            Item.noUseGraphic = true;
            Item.noMelee = true;

            Item.rare = ItemRarityID.Orange;
            Item.value = Item.sellPrice(0, 10, 0, 0);

            Item.shoot = ModContent.ProjectileType<BurnishedRapierProjectile>();
            Item.shootSpeed = 2f;
        }

        public override bool MeleePrefix() => true;

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<InfernalDetritus>(), 5)
                .AddRecipeGroup(RecipeGroupSystem.GoldOrPlatinum, 12)
                .AddIngredient(ItemID.Fireblossom, 3)
                //.AddIngredient(ItemID.HellstoneBar, 3)
                .AddTile(TileID.Hellforge)
                .Register();
        }

        public override bool AltFunctionUse(Player player)
        {
            return true;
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
            // normal shank
            if (player.altFunctionUse == 2)
            {
                SoundEngine.PlaySound(SoundID.Item1, player.Center);
                return true;
            }

            // lungening
            BurnishedRapierPlayer modPlayer = player.GetModPlayer<BurnishedRapierPlayer>();

            Vector2 direction = Main.MouseWorld - player.Center;

            if (direction == Vector2.Zero)
                direction = Vector2.UnitX * player.direction;

            direction.Normalize();

            modPlayer.RapierCharging = true;

            Projectile.NewProjectile(
                source,
                player.Center,
                direction,
                ModContent.ProjectileType<BurnishedRapierLungeProjectile>(),
                damage,
                knockback,
                player.whoAmI
            );

            return false;
        }

        public override bool CanUseItem(Player player)
        {
            BurnishedRapierPlayer modPlayer = player.GetModPlayer<BurnishedRapierPlayer>();

            if (player.altFunctionUse != 2)
            {
                return modPlayer.RapierLungeCooldown <= 0 && !modPlayer.RapierCharging;
            }
            else
            {
                return !modPlayer.RapierCharging;
            }
        }
    }

    public class BurnishedRapierPlayer : ModPlayer
    {
        public bool RapierReboundReady;
        public int RapierLungeCooldown;

        public bool RapierCharging;

        public override void PostUpdate()
        {
            if (RapierLungeCooldown > 0)
                RapierLungeCooldown--;
        }
    }
}
