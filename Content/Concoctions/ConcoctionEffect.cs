namespace OddModName.Content.Concoctions
{
    public struct ConcoctionEffect
    {
        public int BuffType;
        public int Duration;
        public bool Positive;
        public int PointCost;

        public ConcoctionEffect(int buffType, int duration, bool positive, int points)
        {
            BuffType = buffType;
            Duration = duration;
            Positive = positive;
            PointCost = points;
        }
    }
}
