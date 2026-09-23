using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using OddModName.Common.UI;
using OddModName.Content.NPCs;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;

namespace OddModName.Common.Systems
{
    public class InfusionUISystem : ModSystem
    {
        internal UserInterface InfusionInterface;
        internal InfusionUIState InfusionUI;

        private bool closeNPCChatNextFrame;
        public bool IsUIOpen => InfusionInterface?.CurrentState != null;

        public override void UpdateUI(GameTime gameTime)
        {
            //if (Main.playerInventory && ItemSlot.ShiftInUse)
            //{
            //    for (int i = 0; i < Main.LocalPlayer.inventory.Length; i++)
            //    {
            //        Item item = Main.LocalPlayer.inventory[i];

            //        if (item.IsAir)
            //            continue;

            //        int action = ItemSlot.PickItemMovementAction(
            //            Main.LocalPlayer.inventory,
            //            ItemSlot.Context.InventoryItem,
            //            i,
            //            item
            //        );

            //        Main.NewText(
            //            $"Slot {i}: {item.Name} -> action {action}",
            //            Color.Cyan
            //        );
            //    }
            //}

            if (InfusionInterface?.CurrentState == null)
                return;

            if (!Main.playerInventory)
            {
                InfusionUI.ReturnItemToPlayer();
                InfusionInterface.SetState(null);
                return;
            }

            if (closeNPCChatNextFrame)
            {
                closeNPCChatNextFrame = false;

                Main.npcChatText = "";
                Main.LocalPlayer.SetTalkNPC(-1, false);
            }

            Main.LocalPlayer.mouseInterface = true;

            InfusionInterface.Update(gameTime);
        }

        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            int inventoryLayer = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Inventory"));

            if (inventoryLayer != -1)
            {
                layers.Insert(
                    inventoryLayer,
                    new LegacyGameInterfaceLayer(
                        "OddModName: Infusion UI",
                        delegate
                        {
                            InfusionInterface.Draw(Main.spriteBatch, new GameTime());

                            return true;
                        },
                        InterfaceScaleType.UI
                    )
                );
            }
        }

        public void ShowUI()
        {
            Main.playerInventory = true;
            closeNPCChatNextFrame = true;
            InfusionInterface.SetState(InfusionUI);
        }

        public void HideUI()
        {
            InfusionUI.ReturnItemToPlayer();
            InfusionInterface.SetState(null);

            Main.LocalPlayer.mouseInterface = false;
            Main.blockInput = false;

            NPC bioalchemist = Main.npc.FirstOrDefault(npc =>
                npc.active && npc.type == ModContent.NPCType<Bioalchemist>()
            );

            if (bioalchemist != null)
            {
                ((Bioalchemist)bioalchemist.ModNPC).StopHoldingForInfusionUI();
            }
        }

        public override void PreSaveAndQuit()
        {
            if (Main.dedServ)
                return;

            InfusionUI?.ReturnItemToPlayer();
        }

        public override void OnWorldUnload()
        {
            if (InfusionInterface != null)
                InfusionInterface.SetState(null);
        }

        public override void Load()
        {
            if (Main.dedServ)
                return;

            InfusionInterface = new UserInterface();
            InfusionUI = new InfusionUIState();
            InfusionUI.Activate();
            //ItemSlot.OnItemTransferred += OnItemTransferred;
        }

        public override void Unload()
        {
            //ItemSlot.OnItemTransferred -= OnItemTransferred;

            if (Main.dedServ)
                return;

            InfusionUI?.ReturnItemToPlayer();

            InfusionInterface = null;
            InfusionUI = null;
        }

        private void OnItemTransferred(ItemSlot.ItemTransferInfo info)
        {
            Main.NewText(
                $"Transfer: Type={info.ItemType}, From={info.FromContenxt}, To={info.ToContext}, Amount={info.TransferAmount}",
                Color.Cyan
            );
        }

        /// <summary>
        /// Attempts to deposit a shift-clicked item into the custom slot.
        /// Returns true if the item was successfully deposited.
        /// </summary>
        internal bool TryDepositShiftClickedItem(Item item)
        {
            // 1. UI must be open
            if (!IsUIOpen)
                return false;

            // 2. Validate using your existing infusion filter
            if (!InfusionSystem.IsInfusableItem(item))
                return false;

            // 3. Delegate to InfusionUIState to handle slot insertion safely
            return InfusionUI != null && InfusionUI.TryDepositItem(item);
        }
    }
}
