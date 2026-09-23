using Microsoft.Xna.Framework;
using OddModName.Content.Items.Materials;
using OddModName.Content.Projectiles;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Content.Items.Weapons.Ranged
{
    public class Twotap : ModItem
    {
        private Vector2 recoilOffset;
        private float recoilRotation;
        private float appliedRecoilRotation;

        private int ammoMessageCooldown;

        public override void SetStaticDefaults()
        {
            CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
            ItemID.Sets.ItemsThatAllowRepeatedRightClick[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 56;
            Item.height = 16;
            Item.rare = ItemRarityID.Yellow;

            Item.useTime = 35;
            Item.useAnimation = 35;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item11;

            Item.DamageType = DamageClass.Ranged;
            Item.damage = 34;
            Item.crit = 13;
            Item.knockBack = 10f;
            Item.noMelee = true;
            Item.ArmorPenetration = 15;

            Item.shoot = ProjectileID.PurificationPowder;
            Item.shootSpeed = 35;
            Item.useAmmo = AmmoID.Bullet;
            Item.UseSound = null;

            Item.value = Item.sellPrice(0, 75, 0, 0);
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.Shotgun, 1);
            recipe.AddIngredient(ItemID.ClockworkAssaultRifle, 1);
            recipe.AddIngredient(ItemID.ExplosivePowder, 50);
            recipe.AddIngredient<InfernalDetritus>(10);
            recipe.AddTile(TileID.MythrilAnvil);
            recipe.Register();
        }

        public override bool CanConsumeAmmo(Item ammo, Player player)
        {
            return Main.rand.NextFloat() <= 0.33f;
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
            Item ammo = player.ChooseAmmo(Item);

            bool usingMusketBalls =
                ammo != null
                && (ammo.type == ItemID.MusketBall || ammo.type == ItemID.EndlessMusketPouch);

            bool alt = player.altFunctionUse == 2;

            int projectileType;

            if (usingMusketBalls)
            {
                projectileType = alt
                    ? ProjectileID.BulletHighVelocity
                    : ModContent.ProjectileType<TwotapSlug>();
            }
            else
            {
                projectileType = type;
            }

            float recoilAmount = player.altFunctionUse == 2 ? 48f : 24f;
            recoilRotation = player.altFunctionUse == 2 ? 0.60f : 0.36f;

            recoilOffset = -Vector2.Normalize(velocity) * recoilAmount;

            if (alt)
            {
                const int NumProjectiles = 8;

                for (int i = 0; i < NumProjectiles; i++)
                {
                    Vector2 newVelocity = velocity.RotatedByRandom(MathHelper.ToRadians(15));
                    newVelocity *= 1f - Main.rand.NextFloat(0.3f);
                    Projectile projectile = Projectile.NewProjectileDirect(
                        source,
                        position,
                        newVelocity,
                        projectileType,
                        damage / 2,
                        knockback,
                        player.whoAmI
                    );
                }

                SoundEngine.PlaySound(SoundID.Item36);

                return false;
            }
            else
            {
                for (int i = 0; i < 3; i++)
                {
                    Vector2 newVelocity = velocity.RotatedBy(
                        MathHelper.ToRadians((i - 1) * 3f) * 0.1f
                    );

                    Projectile projectile = Projectile.NewProjectileDirect(
                        source,
                        position,
                        newVelocity,
                        projectileType,
                        damage,
                        knockback,
                        player.whoAmI
                    );
                }

                SoundEngine.PlaySound(SoundID.Item38);

                return false;
            }
        }

        public override Vector2? HoldoutOffset()
        {
            return new Vector2(-12f, 0f);
        }

        //public override void ModifyShootStats(
        //    Player player,
        //    ref Vector2 position,
        //    ref Vector2 velocity,
        //    ref int type,
        //    ref int damage,
        //    ref float knockback
        //)
        //{
        //    if (player.altFunctionUse == 2)
        //    {
        //        damage = 55;
        //    }
        //    else
        //    {
        //        damage = 99;
        //    }
        //}

        public override bool CanUseItem(Player player)
        {
            bool alt = player.altFunctionUse == 2;

            Item.autoReuse = true;

            Item ammo = player.ChooseAmmo(Item);

            if (ammo == null)
            {
                if (ammoMessageCooldown <= 0)
                {
                    CombatText.NewText(player.getRect(), Color.Red, "No ammo!");

                    SoundEngine.PlaySound(SoundID.Item149);

                    ammoMessageCooldown = 30;
                }

                return false;
            }

            return true;
        }

        public override void HoldItem(Player player)
        {
            if (ammoMessageCooldown > 0)
                ammoMessageCooldown--;

            player.itemRotation -= appliedRecoilRotation;

            recoilOffset = Vector2.Lerp(recoilOffset, Vector2.Zero, 0.25f);

            recoilRotation = MathHelper.Lerp(recoilRotation, 0f, 0.25f);

            appliedRecoilRotation = -recoilRotation * player.direction;

            player.itemRotation += appliedRecoilRotation;

            player.itemLocation += recoilOffset;
        }
    }
}
