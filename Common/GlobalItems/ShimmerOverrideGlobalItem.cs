using OddModName.Common.Configs;
using Terraria.ID;
using Terraria.ModLoader;

public class ShimmerOverrideGlobalItem : GlobalItem
{
    public override void SetStaticDefaults()
    {
        var config = ModContent.GetInstance<OddModServerConfig>();

        if (!config.QoL.EnableShimmerExtraRecipes)
            return;

        // Dart Pistol -> Dart Rifle
        ItemID.Sets.ShimmerTransformToItem[ItemID.DartPistol] = ItemID.DartRifle;

        // Dart Rifle -> Dart Pistol
        ItemID.Sets.ShimmerTransformToItem[ItemID.DartRifle] = ItemID.DartPistol;

        // Swordfish -> Sawtooth Shark
        ItemID.Sets.ShimmerTransformToItem[ItemID.Swordfish] = ItemID.SawtoothShark;

        // Sawtooth Shark -> Reaver Shark
        ItemID.Sets.ShimmerTransformToItem[ItemID.SawtoothShark] = ItemID.ReaverShark;

        // Reaver Shark -> Swordfish
        ItemID.Sets.ShimmerTransformToItem[ItemID.ReaverShark] = ItemID.Swordfish;

        // Thunder Zapper -> Storm Spear
        ItemID.Sets.ShimmerTransformToItem[ItemID.ThunderStaff] = ItemID.ThunderSpear;

        // Storm Spear -> Thunder Zapper
        ItemID.Sets.ShimmerTransformToItem[ItemID.ThunderSpear] = ItemID.ThunderStaff;
    }
}
