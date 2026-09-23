using OddModName.Systems.Collections;
using Terraria;
using Terraria.GameContent.Creative;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Content.Items.Materials
{
    public class FrostwornScraps : ModItem
    {
        public override void SetStaticDefaults()
        {
            CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 99;
        }

        public override void SetDefaults()
        {
            Item.width = 34;
            Item.height = 34;
            Item.maxStack = 9999;
            Item.value = Item.sellPrice(0, 0, 15, 0);
            Item.rare = ItemRarityID.Blue;
        }
    }

    public class FrostwornScrapsDropModifyGlobalNPC : GlobalNPC
    {
        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
        {
            if (NPCTypeSets.IceEnemies[npc.type])
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<FrostwornScraps>(), 3, 1, 2));
            }
            if (npc.type == NPCID.IceGolem)
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<FrostwornScraps>(), 1, 3, 5));
            }
        }
    }
}
