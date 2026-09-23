using Terraria.ModLoader.Config;

namespace OddModName.Common.Configs
{
    // client configs
    public class OddModClientConfig : ModConfig
    {
        public override ConfigScope Mode => ConfigScope.ClientSide;

        [SeparatePage]
        public WeaponsConfig Weapons { get; set; } = new();
    }

    public class WeaponsConfig
    {
        [SeparatePage]
        public UNBEATABLEConfig UNBEATABLE { get; set; } = new();
    }

    public class UNBEATABLEConfig
    {
        public bool ShowBeatText { get; set; } = true;
    }

    // server configs
    public class OddModServerConfig : ModConfig
    {
        public override ConfigScope Mode => ConfigScope.ServerSide;

        [SeparatePage]
        public QoLConfig QoL { get; set; } = new();
    }

    public class QoLConfig
    {
        public bool EnableExtraRecipes { get; set; } = true;

        public bool EnableShimmerExtraRecipes { get; set; } = true;

        public bool EnableItemChanges { get; set; } = true;

        public bool EnableArmorChanges { get; set; } = true;
    }
}
