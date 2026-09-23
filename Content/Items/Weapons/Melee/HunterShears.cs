using Microsoft.Xna.Framework;
using OddModName.Common.Players;
using OddModName.Content.Items.Materials;
using OddModName.Content.Projectiles.Weapons;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Content.Items.Weapons.Melee
{
    public class HunterShears : ModItem
    {
        public int attackType = 0;
        public int comboExpireTimer = 0;

        public override void SetStaticDefaults()
        {
            CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
        }

        public override void SetDefaults()
        {
            Item.width = 76;
            Item.height = 70;
            Item.value = Item.sellPrice(0, 25, 0, 0);
            Item.rare = ItemRarityID.LightRed;

            Item.useTime = 45;
            Item.useAnimation = 45;
            Item.autoReuse = true;
            Item.useStyle = ItemUseStyleID.Shoot;

            Item.knockBack = 9;
            Item.damage = 75;
            Item.crit = 20;
            Item.DamageType = DamageClass.Melee;
            Item.noMelee = true;
            Item.noUseGraphic = true;

            Item.shoot = ModContent.ProjectileType<MasterShearProjectile>();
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
                ShearsPlayer modPlayer = player.GetModPlayer<ShearsPlayer>();

                if (modPlayer.DashCooldown > 0 && !player.mount.Active)
                {
                    return false;
                }

                Vector2 direction = Main.MouseWorld - player.Center;

                if (direction != Vector2.Zero)
                {
                    direction.Normalize();
                    modPlayer.DashDirection = direction;
                }

                modPlayer.DashCooldown = 60;
                modPlayer.DashTime = 15;
                modPlayer.MaxDashImmunityFrames = 12;
                modPlayer.DashImmunityTriggered = false;

                attackType = 2;
                Projectile.NewProjectile(
                    source,
                    position,
                    velocity,
                    type,
                    damage,
                    knockback,
                    Main.myPlayer,
                    attackType
                );
                attackType = (attackType + 1) % 3;
                comboExpireTimer = 0;
                return false;
            }
            else
            {
                Projectile.NewProjectile(
                    source,
                    position,
                    velocity,
                    type,
                    damage,
                    knockback,
                    Main.myPlayer,
                    attackType
                );
                attackType = (attackType + 1) % 3;
                comboExpireTimer = 0;
                return false;
            }
        }

        public override void UpdateInventory(Player player)
        {
            if (comboExpireTimer++ >= 120)
            {
                attackType = 0;
            }
        }

        public override bool CanUseItem(Player player)
        {
            if (player.altFunctionUse == 2)
            {
                ShearsPlayer modPlayer = player.GetModPlayer<ShearsPlayer>();
                return !(modPlayer.DashCooldown > 0);
            }
            else
            {
                return base.CanUseItem(player);
            }
        }

        public override bool MeleePrefix()
        {
            return true;
        }

        public override bool AltFunctionUse(Player player)
        {
            return true;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.CobaltNaginata, 2);
            recipe.AddIngredient<PetrolithicShard>(5);
            recipe.AddTile(TileID.CrystalBall);
            recipe.Register();
        }
    }
}
