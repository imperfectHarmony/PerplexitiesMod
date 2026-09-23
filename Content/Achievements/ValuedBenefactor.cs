using Terraria.Achievements;
using Terraria.GameContent.Achievements;
using Terraria.ModLoader;

namespace OddModName.Content.Achievements
{
    public class ValuedBenefactor : ModAchievement
    {
        public CustomFlagCondition AlchemyTableAcquired { get; private set; }

        public override void SetStaticDefaults()
        {
            Achievement.SetCategory(AchievementCategory.Collector);
            AlchemyTableAcquired = AddCondition();
        }
    }
}
