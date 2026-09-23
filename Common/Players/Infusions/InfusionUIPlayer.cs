using Microsoft.Xna.Framework.Input;
using OddModName.Common.Systems;
using Terraria;
using Terraria.GameInput;
using Terraria.ModLoader;
using Terraria.UI;

namespace OddModName.Common.Players
{
    public class InfusionUIPlayer : ModPlayer
    {
        private InfusionUISystem uiSystem = ModContent.GetInstance<InfusionUISystem>();

        public override bool ShiftClickSlot(Item[] inventory, int context, int slot)
        {
            // Only care about normal inventory slots
            if (context == ItemSlot.Context.InventoryItem)
            {
                Item item = inventory[slot];

                // Fetch our system instance

                // Attempt to deposit into the custom slot
                if (uiSystem.TryDepositShiftClickedItem(item))
                {
                    // Returning true tells tModLoader "We handled this shift click, don't trash or store it"
                    return true;
                }
            }

            return base.ShiftClickSlot(inventory, context, slot);
        }

        public override void ProcessTriggers(TriggersSet triggersSet)
        {
            // Check if ESC is pressed using XNA Keyboard State
            if (Main.keyState.IsKeyDown(Keys.Escape) && PlayerInput.Triggers.JustPressed.Inventory)
            {
                if (uiSystem?.InfusionInterface.CurrentState != null)
                {
                    // Block vanilla inventory menu
                    Main.blockInput = true;

                    // Close UI
                    uiSystem.HideUI();
                    PlayerInput.Triggers.JustPressed.Inventory = false;

                    // just to be safe
                    Main.LocalPlayer.mouseInterface = false;
                    Main.blockInput = false;
                }
            }
        }
    }
}
