using Microsoft.Xna.Framework;

namespace OddModName.Content.Infusions.Effects
{
    public class NoneInfusion : InfusionDefinition
    {
        public override InfusionID ID => InfusionID.None;

        public override Color NameColor => Color.Gray;
    }
}
