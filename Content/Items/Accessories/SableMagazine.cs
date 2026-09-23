using Microsoft.Xna.Framework;
using OddModName.Common.Systems.RecipeSystems;
using OddModName.Content.Items.Materials;
using OddModName.Content.Projectiles;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace OddModName.Content.Items.Accessories
{
    public class SableMagazine : ModItem
    {
        public const float DamageBonus = 12f;
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(DamageBonus);

        public override void SetStaticDefaults()
        {
            CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
        }

        public override void SetDefaults()
        {
            Item.width = 52;
            Item.height = 42;
            Item.maxStack = 1;
            Item.rare = ItemRarityID.LightRed;
            Item.value = 50000;
            Item.accessory = true;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient<PetrolithicShard>(5);
            recipe.AddIngredient(ItemID.SoulofMight, 5);
            recipe.AddIngredient(ItemID.SilverHelmet, 1);
            recipe.AddIngredient(ItemID.SilverChainmail, 1);
            recipe.AddIngredient(ItemID.SilverGreaves, 1);
            recipe.AddIngredient(ItemID.HallowedBar, 10);
            recipe.AddRecipeGroup(RecipeGroupSystem.SilverOrTungsten, 10);
            recipe.AddIngredient(ItemID.EmptyBullet, 10);
            recipe.AddIngredient(ItemID.ExplosivePowder, 10);
            recipe.AddTile(TileID.TinkerersWorkbench);
            recipe.Register();
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<SableMagazinePlayer>().EnableSeekerRounds();
            player.GetDamage(DamageClass.Generic) += (DamageBonus / 100f);
        }
    }

    public class SableMagazinePlayer : ModPlayer
    {
        private const int SableSeekerCooldownMax = 60 * 7;

        private int SableSeekerCooldown;

        public bool ShootSeekerRounds { get; private set; }
        public int SilverSeekerDamage = 50;

        public override void ResetEffects()
        {
            ShootSeekerRounds = false;
        }

        public override void PostUpdate()
        {
            if (SableSeekerCooldown > 0)
            {
                SableSeekerCooldown--;

                // cd just finished
                if (SableSeekerCooldown == 0 && ShootSeekerRounds)
                {
                    SoundEngine.PlaySound(SoundID.MaxMana, Player.Center);
                }
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (ShootSeekerRounds && SableSeekerCooldown <= 0)
            {
                int SeekersDeployed = Main.rand.Next(6) + 7;
                for (int i = 0; i < SeekersDeployed; i++)
                {
                    SpawnSilverSeeker(Player, target);
                }

                SableSeekerCooldown = SableSeekerCooldownMax;
            }
        }

        public void EnableSeekerRounds()
        {
            ShootSeekerRounds = true;
        }

        private void SpawnSilverSeeker(Player player, NPC target)
        {
            // direction the player is aiming.
            Vector2 aim = player.DirectionTo(Main.MouseWorld);

            // behind player aim
            Vector2 backwards = -aim;

            // perpendicular direction to the aim
            Vector2 side = new Vector2(-aim.Y, aim.X);

            // randomly launch to either side of the aim
            float sideAmount = Main.rand.NextFloat(-1.0f, 1.0f);

            Vector2 launchDirection = (backwards + side * sideAmount).SafeNormalize(Vector2.UnitX);

            Vector2 velocity = launchDirection * 12f;

            // spawn slightly in front of the player
            Vector2 spawnPosition = player.Center - launchDirection * 20f;

            Projectile.NewProjectile(
                player.GetSource_OnHit(target),
                spawnPosition,
                velocity,
                ModContent.ProjectileType<SilverSeeker>(),
                SilverSeekerDamage,
                0f,
                player.whoAmI,
                // ai[0] = launch timer
                0f,
                // ai[1] = target NPC index
                target.whoAmI,
                // ai[2] unused
                0f
            );

            SoundEngine.PlaySound(SoundID.Item9, player.Center);
        }
    }
}
