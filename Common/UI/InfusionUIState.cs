using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using OddModName.Common.Systems;
using OddModName.Content.Infusions;
using OddModName.Content.NPCs;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.UI;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;

namespace OddModName.Common.UI
{
    public class InfusionUIState : UIState
    {
        private UIPanel panel;

        private Item[] infusionItem = new Item[1];
        private InfusionItemSlot itemSlot;

        private UIList infusionList;
        private UIScrollbar infusionScrollbar;

        private UIText itemLabel;

        private UITextPanel<string> applyButton;

        private InfusionDefinition selectedInfusion;

        private List<InfusionListItem> infusionListItems = new List<InfusionListItem>();

        public override void OnInitialize()
        {
            // -------------------------------------------------
            // Main panel
            // -------------------------------------------------

            panel = new UIPanel();

            panel.Width.Set(500f, 0f);
            panel.Height.Set(260f, 0f);

            panel.HAlign = 0.5f;
            panel.VAlign = 0.5f;
            panel.Top.Set(-80f, 0f);

            Append(panel);

            // -------------------------------------------------
            // Close button
            // -------------------------------------------------

            UITextPanel<string> closeButton = new UITextPanel<string>("Close");

            closeButton.Width.Set(100f, 0f);
            closeButton.Height.Set(40f, 0f);

            closeButton.Left.Set(300f, 0f);
            closeButton.Top.Set(200f, 0f);

            closeButton.OnLeftClick += (evt, element) =>
            {
                ModContent.GetInstance<InfusionUISystem>().HideUI();
                SoundEngine.PlaySound(SoundID.MenuClose);
            };

            panel.Append(closeButton);

            // -------------------------------------------------
            // Apply button
            // -------------------------------------------------

            applyButton = new UITextPanel<string>("Apply Infusion");

            applyButton.Width.Set(170f, 0f);
            applyButton.Height.Set(40f, 0f);

            applyButton.Left.Set(30f, 0f);
            applyButton.Top.Set(200f, 0f);

            applyButton.OnLeftClick += OnApplyClicked;

            panel.Append(applyButton);

            // -------------------------------------------------
            // Item slot
            // -------------------------------------------------

            infusionItem[0] = new Item();
            infusionItem[0].TurnToAir();

            itemSlot = new InfusionItemSlot(infusionItem, 0);

            itemSlot.Left.Set(25f, 0f);
            itemSlot.Top.Set(35f, 0f);

            panel.Append(itemSlot);

            // -------------------------------------------------
            // Item label
            // -------------------------------------------------

            itemLabel = new UIText("Place an item here");

            itemLabel.Left.Set(120f, 0f);
            itemLabel.Top.Set(35f, 0f);

            panel.Append(itemLabel);

            // -------------------------------------------------
            // Infusion list
            // -------------------------------------------------

            infusionList = new UIList();

            infusionList.Width.Set(-25f, 1f);
            infusionList.Height.Set(100f, 0f);

            infusionList.Left.Set(25f, 0f);
            infusionList.Top.Set(80f, 0f);

            infusionList.ListPadding = 2f;

            panel.Append(infusionList);

            // -------------------------------------------------
            // Scrollbar
            // -------------------------------------------------

            infusionScrollbar = new UIScrollbar();

            infusionScrollbar.Height.Set(100f, 0f);

            infusionScrollbar.Left.Set(-20f, 1f);
            infusionScrollbar.Top.Set(80f, 0f);

            panel.Append(infusionScrollbar);

            infusionList.SetScrollbar(infusionScrollbar);

            // -------------------------------------------------
            // Initial state
            // -------------------------------------------------

            RefreshInfusionList();
        }

        // =====================================================
        // LIST MANAGEMENT
        // =====================================================

        public void RefreshInfusionList()
        {
            if (infusionList == null)
                return;

            infusionList.Clear();
            infusionListItems.Clear();

            selectedInfusion = null;

            Item item = infusionItem[0];

            // -------------------------------------------------
            // No item
            // -------------------------------------------------

            if (item == null || item.IsAir)
            {
                itemLabel.SetText("Place an item here");
                itemLabel.TextColor = Color.White;

                applyButton.SetText("Apply Infusion");

                return;
            }

            itemLabel.SetText(item.AffixName());
            itemLabel.TextColor = ItemRarity.GetColor(item.rare);

            // -------------------------------------------------
            // Get applicable infusions
            // -------------------------------------------------

            List<InfusionDefinition> applicable = new List<InfusionDefinition>(
                InfusionSystem.GetApplicableInfusions(item)
            );

            // -------------------------------------------------
            // Add "No Infusion" as an explicit UI option.
            // GetApplicableInfusions intentionally excludes it.
            // -------------------------------------------------

            InfusionDefinition noneInfusion = InfusionLoader.GetOrDefault(InfusionID.None);

            if (noneInfusion != null)
            {
                applicable.Insert(0, noneInfusion);
            }

            if (applicable.Count == 0)
            {
                applyButton.SetText("Apply Infusion");

                return;
            }

            // -------------------------------------------------
            // Find the item's current infusion.
            // -------------------------------------------------

            InfusionID currentID =
                item.GetGlobalItem<Common.GlobalItems.InfusionGlobalItem>().Infusion;

            // -------------------------------------------------
            // Create list entries.
            // -------------------------------------------------

            foreach (InfusionDefinition definition in applicable)
            {
                InfusionListItem listItem = new InfusionListItem(definition, this);

                infusionList.Add(listItem);
                infusionListItems.Add(listItem);

                // Automatically select the item's current infusion.
                if (definition.ID == currentID)
                {
                    selectedInfusion = definition;
                }
            }

            infusionList.Recalculate();
            // -------------------------------------------------
            // Fallback.
            //
            // This should only really happen if the item's current
            // infusion is no longer applicable.
            // -------------------------------------------------

            if (selectedInfusion == null)
            {
                selectedInfusion = applicable[0];
            }

            UpdateListSelection();
        }

        public void SelectInfusion(InfusionDefinition definition)
        {
            selectedInfusion = definition;

            UpdateListSelection();

            SoundEngine.PlaySound(SoundID.MenuTick);
        }

        private void UpdateListSelection()
        {
            foreach (InfusionListItem listItem in infusionListItems)
            {
                bool isSelected =
                    selectedInfusion != null && listItem.Definition.ID == selectedInfusion.ID;

                listItem.SetSelected(isSelected);
            }
        }

        // =====================================================
        // APPLY BUTTON
        // =====================================================

        private void OnApplyClicked(UIMouseEvent evt, UIElement element)
        {
            Item item = infusionItem[0];

            if (item == null || item.IsAir)
                return;

            if (selectedInfusion == null)
                return;

            bool success = InfusionSystem.TryApplyInfusion(item, selectedInfusion.ID);

            if (!success)
                return;

            SoundEngine.PlaySound(SoundID.Item122);

            // Rebuild the list so the newly applied infusion
            // is now the selected one.
            RefreshInfusionList();
        }

        // =====================================================
        // ITEM RETURN
        // =====================================================

        public void ReturnItemToPlayer()
        {
            Item item = infusionItem[0];

            if (item == null || item.IsAir)
                return;

            Player player = Main.LocalPlayer;

            // Find an empty inventory slot.
            for (int i = 0; i < player.inventory.Length; i++)
            {
                if (player.inventory[i] == null || player.inventory[i].IsAir)
                {
                    player.inventory[i] = item.Clone();

                    SoundEngine.PlaySound(SoundID.Grab);

                    infusionItem[0].TurnToAir();

                    RefreshInfusionList();

                    return;
                }
            }

            // Inventory full: drop the item.
            Item.NewItem(
                player.GetSource_Misc("Infusion UI"),
                player.getRect(),
                item.type,
                item.stack
            );

            infusionItem[0].TurnToAir();

            RefreshInfusionList();
        }

        // =====================================================
        // UPDATE
        // =====================================================

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            NPC bioalchemist = Main.npc.FirstOrDefault(npc =>
                npc.active && npc.type == ModContent.NPCType<Bioalchemist>()
            );

            if (bioalchemist == null)
            {
                ModContent.GetInstance<InfusionUISystem>().HideUI();

                return;
            }

            ((Bioalchemist)bioalchemist.ModNPC).HoldForInfusionUI(Main.LocalPlayer);

            if (Vector2.Distance(Main.LocalPlayer.Center, bioalchemist.Center) > 100f)
            {
                ModContent.GetInstance<InfusionUISystem>().HideUI();

                return;
            }

            if (
                infusionItem[0] != null
                && !infusionItem[0].IsAir
                && !InfusionSystem.IsInfusableItem(infusionItem[0])
            )
            {
                ReturnItemToPlayer();
            }
        }

        // =====================================================
        // SHIFT-CLICK DEPOSIT
        // =====================================================

        internal bool TryDepositItem(Item item)
        {
            ref Item targetSlot = ref infusionItem[0];

            if (!targetSlot.IsAir)
                return false;

            targetSlot = item.Clone();
            item.TurnToAir();

            SoundEngine.PlaySound(SoundID.Grab);

            RefreshInfusionList();

            return true;
        }
    }
}
