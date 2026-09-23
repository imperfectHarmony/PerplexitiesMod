using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OddModName.Common.Systems;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;

namespace OddModName.Common.UI
{
    public class InfusionItemSlot : UIElement
    {
        private readonly Item[] items;
        private readonly int slot;

        public InfusionItemSlot(Item[] items, int slot)
        {
            this.items = items;
            this.slot = slot;

            Width.Set(52f, 0f);
            Height.Set(52f, 0f);
        }

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            CalculatedStyle dimensions = GetDimensions();

            ItemSlot.Draw(
                spriteBatch,
                items,
                ItemSlot.Context.InventoryItem,
                slot,
                dimensions.Position(),
                Color.White
            );

            // Tooltip
            if (IsMouseHovering && !items[slot].IsAir)
            {
                Main.HoverItem = items[slot].Clone();
                Main.hoverItemName = Main.HoverItem.Name;
            }
        }

        //    if (Main.keyState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.LeftShift) ||
        //Main.keyState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.RightShift))
        //        {
        //            // Check if clicking player inventory to move to custom slot
        //            if (Main.mouseItem.IsAir && !slotItem.IsAir)
        //            {
        //                // Move from custom slot to player inventory
        //                Main.mouseItem = slotItem.Clone();
        //                slotItem.SetDefaults(ItemID.None);
        //                SoundEngine.PlaySound(SoundID.MenuTick);
        //            }
        //            else if (!Main.mouseItem.IsAir && (slotItem.IsAir || slotItem.type == Main.mouseItem.type) && InfusionSystem.IsInfusableItem(slotItem))
        //            {
        //                // Move/stack from player inventory/cursor to custom slot
        //                // Add your validation check here (e.g., item type restrictions)
        //                if (slotItem.IsAir)
        //                {
        //                    slotItem = Main.mouseItem.Clone();
        //                    Main.mouseItem.SetDefaults(0);
        //                    SoundEngine.PlaySound(SoundID.MenuTick);
        //                }
        //            }
        //        }

        public override void LeftMouseDown(UIMouseEvent evt)
        {
            Player player = Main.LocalPlayer;

            if (player.itemAnimation > 0 || player.itemTime > 0)
                return;

            Item mouseItem = Main.mouseItem;
            Item slotItem = items[slot];

            if (ItemSlot.ShiftInUse)
            {
                if (!slotItem.IsAir && InfusionSystem.IsInfusableItem(slotItem))
                {
                    // Transfer items[slot] into player's main inventory (slots 0 to 49)
                    items[slot] = player.GetItem(
                        player.whoAmI,
                        slotItem,
                        GetItemSettings.InventoryEntityToPlayerInventorySettings
                    );

                    SoundEngine.PlaySound(SoundID.Grab);

                    ModContent.GetInstance<InfusionUISystem>().InfusionUI.RefreshInfusionList();

                    // Sync if multiplayer
                    if (Main.netMode == NetmodeID.MultiplayerClient)
                    {
                        NetMessage.SendData(MessageID.SyncEquipment, -1, -1, null, player.whoAmI);
                    }
                }
                return; // Don't continue to normal click logic
            }

            // ---------------------------------------------
            // Cursor is empty: take the item out.
            // ---------------------------------------------

            if (mouseItem.IsAir)
            {
                if (!slotItem.IsAir)
                {
                    Utils.Swap(ref items[slot], ref Main.mouseItem);
                    SoundEngine.PlaySound(SoundID.Grab);
                    ModContent.GetInstance<InfusionUISystem>().InfusionUI.RefreshInfusionList();
                }

                return;
            }

            // ---------------------------------------------
            // Cursor has an item.
            // It must be infusable before entering the slot.
            // ---------------------------------------------

            if (!InfusionSystem.IsInfusableItem(mouseItem))
            {
                //Main.NewText(
                //    "That item cannot be infused.",
                //    Color.Red
                //);

                return;
            }

            // ---------------------------------------------
            // Empty slot OR swapping with another item.
            // ---------------------------------------------

            Utils.Swap(ref items[slot], ref Main.mouseItem);

            SoundEngine.PlaySound(SoundID.Grab);

            ModContent.GetInstance<InfusionUISystem>().InfusionUI.RefreshInfusionList();
        }

        public override void MouseOver(UIMouseEvent evt)
        {
            base.MouseOver(evt);

            Main.LocalPlayer.mouseInterface = true;

            if (!items[slot].IsAir)
            {
                Main.HoverItem = items[slot].Clone();
                Main.hoverItemName = Main.HoverItem.Name;
            }
        }
    }
}
