using System.Collections.Generic;

namespace OddModName.Content.Infusions
{
    public static class InfusionLoader
    {
        private static readonly Dictionary<InfusionID, InfusionDefinition> Infusions = new();

        public static void Register(InfusionDefinition infusion)
        {
            Infusions[infusion.ID] = infusion;
        }

        public static InfusionDefinition Get(InfusionID id)
        {
            return Infusions[id];
        }

        public static IEnumerable<InfusionDefinition> GetAll()
        {
            return Infusions.Values;
        }

        public static InfusionDefinition GetOrDefault(InfusionID id)
        {
            if (Infusions.TryGetValue(id, out InfusionDefinition infusion))
                return infusion;

            if (Infusions.TryGetValue(InfusionID.None, out InfusionDefinition none))
                return none;

            return null;
        }
    }
}
