using OddModName.Content.NPCs;
using Terraria.GameContent.Personalities;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Common.GlobalNPCs
{
    public class BioalchemistHappiness : GlobalNPC
    {
        public override void SetStaticDefaults()
        {
            // Loves
            NPCHappiness.Get(NPCID.Steampunker).SetNPCAffection<Bioalchemist>(AffectionLevel.Love);

            NPCHappiness.Get(NPCID.BestiaryGirl).SetNPCAffection<Bioalchemist>(AffectionLevel.Love);

            NPCHappiness.Get(NPCID.Dryad).SetNPCAffection<Bioalchemist>(AffectionLevel.Love);

            // Likes
            NPCHappiness
                .Get(NPCID.GoblinTinkerer)
                .SetNPCAffection<Bioalchemist>(AffectionLevel.Like);

            NPCHappiness.Get(NPCID.WitchDoctor).SetNPCAffection<Bioalchemist>(AffectionLevel.Like);

            NPCHappiness.Get(NPCID.Cyborg).SetNPCAffection<Bioalchemist>(AffectionLevel.Like);

            // Dislikes
            NPCHappiness
                .Get(NPCID.ArmsDealer)
                .SetNPCAffection<Bioalchemist>(AffectionLevel.Dislike);

            NPCHappiness.Get(NPCID.Nurse).SetNPCAffection<Bioalchemist>(AffectionLevel.Dislike);

            NPCHappiness.Get(NPCID.PartyGirl).SetNPCAffection<Bioalchemist>(AffectionLevel.Dislike);

            // Hates
            NPCHappiness
                .Get(NPCID.Demolitionist)
                .SetNPCAffection<Bioalchemist>(AffectionLevel.Hate);

            NPCHappiness.Get(NPCID.Wizard).SetNPCAffection<Bioalchemist>(AffectionLevel.Hate);
        }
    }
}
