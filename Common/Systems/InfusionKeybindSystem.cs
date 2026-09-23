using Microsoft.Xna.Framework.Input;
using Terraria.ModLoader;

namespace OddModName.Common.Systems
{
    public class InfusionKeybindSystem : ModSystem
    {
        public static ModKeybind ClearInfuseKeybind;
        public static ModKeybind InfuseGritKeybind;
        public static ModKeybind InfuseVersatilityKeybind;
        public static ModKeybind InfuseClarityKeybind;

        public static ModKeybind ClarityCurseKeybind;

        public override void Load()
        {
            ClearInfuseKeybind = KeybindLoader.RegisterKeybind(Mod, "ClearInfuse", Keys.F7);
            InfuseGritKeybind = KeybindLoader.RegisterKeybind(Mod, "InfuseGrit", Keys.F8);
            InfuseVersatilityKeybind = KeybindLoader.RegisterKeybind(
                Mod,
                "InfuseVersatility",
                Keys.F9
            );
            InfuseClarityKeybind = KeybindLoader.RegisterKeybind(Mod, "InfuseClarity", Keys.F10);

            ClarityCurseKeybind = KeybindLoader.RegisterKeybind(Mod, "ClarityCurse", Keys.O);
        }

        public override void Unload()
        {
            ClearInfuseKeybind = null;
            InfuseGritKeybind = null;
            InfuseVersatilityKeybind = null;
            InfuseClarityKeybind = null;

            ClarityCurseKeybind = null;
        }
    }
}
