using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OddModName.Content.Infusions;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.UI;

namespace OddModName.Common.UI
{
    public class InfusionListItem : UIElement
    {
        private readonly InfusionDefinition definition;
        private readonly InfusionUIState parentUI;

        public InfusionDefinition Definition => definition;

        private bool selected;

        public InfusionListItem(InfusionDefinition definition, InfusionUIState parentUI)
        {
            this.definition = definition;
            this.parentUI = parentUI;

            Width.Set(-20f, 1f);
            Height.Set(34f, 0f);

            MarginBottom = 2f;
        }

        public void SetSelected(bool value)
        {
            selected = value;
        }

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            CalculatedStyle dimensions = GetDimensions();

            Rectangle rectangle = dimensions.ToRectangle();

            // -------------------------------------------------
            // Selection border
            // -------------------------------------------------

            if (selected)
            {
                // Draw the white selection background using full bounds
                Utils.DrawInvBG(
                    spriteBatch,
                    rectangle,
                    Color.White // Tip: Gold or White stands out well
                );
            }

            // -------------------------------------------------
            // Background
            // -------------------------------------------------

            Rectangle innerRectangle = rectangle;

            if (selected)
            {
                // Shrink the inner box by 2px on all sides so the gold/white
                // selection box shows around the edges without being clipped by UIList
                innerRectangle.Inflate(-5, -5);
            }

            Color backgroundColor = IsMouseHovering
                ? new Color(85, 130, 195)
                : new Color(70, 110, 175);

            Utils.DrawInvBG(spriteBatch, innerRectangle, backgroundColor);

            // -------------------------------------------------
            // Infusion name
            // -------------------------------------------------

            Utils.DrawBorderString(
                spriteBatch,
                definition.DisplayName.Value,
                new Vector2(dimensions.X + 10f, dimensions.Y + 6f),
                definition.NameColor
            );
        }

        public override void LeftClick(UIMouseEvent evt)
        {
            parentUI.SelectInfusion(definition);

            SoundEngine.PlaySound(SoundID.MenuTick);
        }

        public override void MouseOver(UIMouseEvent evt)
        {
            base.MouseOver(evt);

            Main.LocalPlayer.mouseInterface = true;
        }
    }
}
