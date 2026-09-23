using OddModName.Content.Items.Materials;
using Terraria;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace OddModName.Content.Items.Accessories
{
    public class HunterSigil : ModItem
    {
        public static readonly int AdditiveDamageBonus = 15;
        public static readonly int MeleeAttackSpeedBonus = 15;
        public static readonly int MeleeArmourPenetration = 15;
        public static readonly int MeleeCritBonus = 15;

        public override LocalizedText Tooltip =>
            base.Tooltip.WithFormatArgs(
                AdditiveDamageBonus,
                MeleeAttackSpeedBonus,
                MeleeArmourPenetration,
                MeleeCritBonus
            );

        public override void SetStaticDefaults()
        {
            CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
        }

        public override void SetDefaults()
        {
            Item.width = 34;
            Item.height = 34;
            Item.maxStack = 1;
            Item.rare = ItemRarityID.LightRed;
            Item.value = 50000;
            Item.accessory = true;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient<PetrolithicShard>(5);
            recipe.AddIngredient(ItemID.SoulofMight, 3);
            recipe.AddIngredient(ItemID.WarriorEmblem, 1);
            recipe.AddIngredient(ItemID.SharkToothNecklace, 1);
            recipe.AddTile(TileID.TinkerersWorkbench);
            recipe.Register();
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(DamageClass.Melee) += AdditiveDamageBonus / 100f;
            player.GetCritChance(DamageClass.Melee) += MeleeCritBonus;
            player.GetAttackSpeed(DamageClass.Melee) += MeleeAttackSpeedBonus / 100f;
            player.GetArmorPenetration(DamageClass.Melee) += MeleeArmourPenetration;
        }
    }
}
