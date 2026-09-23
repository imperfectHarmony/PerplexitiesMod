using Microsoft.Xna.Framework;
using OddModName.Common.Projectiles;
using OddModName.Content.Items.Materials;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace OddModName.Content.Items.Accessories
{
    public class ShockProd : ModItem
    {
        public const int CritBonus = 5;
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(CritBonus);

        public override void SetStaticDefaults()
        {
            CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
        }

        public override void SetDefaults()
        {
            Item.width = 50;
            Item.height = 50;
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
            recipe.AddIngredient(ItemID.CopperHelmet, 1);
            recipe.AddIngredient(ItemID.CopperChainmail, 1);
            recipe.AddIngredient(ItemID.CopperGreaves, 1);
            recipe.AddIngredient(ItemID.Cog, 10);
            recipe.AddTile(TileID.TinkerersWorkbench);
            recipe.Register();
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<ShockProdPlayer>().EnableShockProd();
            player.GetCritChance(DamageClass.Generic) += CritBonus;
        }
    }

    public class ShockProdPlayer : ModPlayer
    {
        private const int ShockProdCooldownMax = 60 * 5;

        private int shockProdCooldown;

        public bool HasShockProd { get; private set; }

        public override void ResetEffects()
        {
            HasShockProd = false;
        }

        public override void PostUpdate()
        {
            if (shockProdCooldown > 0)
            {
                shockProdCooldown--;

                // Cooldown just finished.
                if (shockProdCooldown == 0 && HasShockProd)
                {
                    SoundEngine.PlaySound(SoundID.MaxMana, Player.Center);

                    CombatText.NewText(Player.getRect(), Color.Cyan, "Ready to zap!");
                }
            }

            // Shock Prod is ready.
            if (HasShockProd && shockProdCooldown <= 0)
            {
                if (Main.rand.NextBool(8))
                {
                    Dust dust = Dust.NewDustDirect(
                        Player.position,
                        Player.width,
                        Player.height,
                        DustID.Electric
                    );

                    dust.noGravity = true;
                    dust.velocity *= 0.3f;
                    dust.scale = 0.8f;
                }
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (!HasShockProd)
                return;

            if (!hit.Crit)
                return;

            // on cooldown
            if (shockProdCooldown > 0)
                return;

            if (!target.active || target.friendly || target.dontTakeDamage)
                return;

            if (Main.myPlayer != Player.whoAmI)
                return;

            shockProdCooldown = ShockProdCooldownMax;

            for (int i = 0; i < 12; i++)
            {
                Dust dust = Dust.NewDustDirect(
                    Player.position,
                    Player.width,
                    Player.height,
                    DustID.Electric
                );

                dust.noGravity = true;
                dust.velocity *= 2f;
                dust.scale = 1.2f;
            }

            Projectile.NewProjectile(
                Player.GetSource_OnHit(target),
                Player.Center,
                Vector2.Zero,
                ModContent.ProjectileType<ShockProdChainLightning>(),
                damageDone / 2,
                0f,
                Player.whoAmI,
                target.whoAmI, // ai[0] = target to chase
                -1f, // ai[1] = previous target
                0f // ai[2] = jump count
            );

            SoundEngine.PlaySound(SoundID.Item94);
        }

        public void EnableShockProd()
        {
            HasShockProd = true;
        }
    }
}
