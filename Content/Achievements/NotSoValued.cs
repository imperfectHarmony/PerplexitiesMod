using Terraria.Achievements;
using Terraria.GameContent.Achievements;
using Terraria.ModLoader;

namespace OddModName.Content.Achievements
{
    public class NotSoValued : ModAchievement
    {
        public CustomFlagCondition PoopAcquired { get; private set; }

        public override void SetStaticDefaults()
        {
            Achievement.SetCategory(AchievementCategory.Collector);
            PoopAcquired = AddCondition();
        }
    }
}
