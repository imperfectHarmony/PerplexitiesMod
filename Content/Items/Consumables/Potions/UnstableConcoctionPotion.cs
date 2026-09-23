using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OddModName.Common.Systems;
using OddModName.Content.Concoctions;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace OddModName.Content.Items.Consumables.Potions
{
    public class UnstableConcoctionPotion : ModItem
    {
        public override string Texture =>
            "OddModName/Content/Items/Consumables/Potions/UnstableConcoctionPotion";

        public List<ConcoctionEffect> Effects = new();

        // World-time at which the concoction was created.
        public double CreationTime;

        // How long until the concoction begins to denature.
        public const double DenaturationTime = 60 * 60 * 12;

        public const double DenaturationInterval = 60 * 60 * 3;

        // World-time at which the next denaturation occurs.
        public double NextDenaturationTime;

        public bool HasPositiveEffects => Effects.Any(effect => effect.Positive);

        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 30;

            Item.maxStack = 1;
            Item.consumable = true;

            Item.useStyle = ItemUseStyleID.DrinkLiquid;
            Item.useTime = 17;
            Item.useAnimation = 17;

            Item.UseSound = SoundID.Item3;

            Item.value = Item.buyPrice(silver: 50);
            Item.rare = ItemRarityID.Orange;
        }

        public override bool CanUseItem(Player player)
        {
            return Effects.Count > 0;
        }

        public override bool? UseItem(Player player)
        {
            foreach (ConcoctionEffect effect in Effects)
            {
                player.AddBuff(effect.BuffType, effect.Duration);
            }

            return true;
        }

        public override void SaveData(TagCompound tag)
        {
            tag["CreationTime"] = CreationTime;

            List<TagCompound> effects = new();

            foreach (ConcoctionEffect effect in Effects)
            {
                effects.Add(
                    new TagCompound
                    {
                        ["BuffType"] = effect.BuffType,
                        ["Duration"] = effect.Duration,
                        ["Positive"] = effect.Positive,
                        ["Points"] = effect.PointCost,
                    }
                );
            }

            tag["Effects"] = effects;
            tag["NextDenaturationTime"] = NextDenaturationTime;
        }

        public override void LoadData(TagCompound tag)
        {
            CreationTime = tag.GetDouble("CreationTime");

            Effects.Clear();

            foreach (TagCompound effectTag in tag.GetList<TagCompound>("Effects"))
            {
                Effects.Add(
                    new ConcoctionEffect(
                        effectTag.GetInt("BuffType"),
                        effectTag.GetInt("Duration"),
                        effectTag.GetBool("Positive"),
                        effectTag.GetInt("Points")
                    )
                );
            }

            if (tag.ContainsKey("NextDenaturationTime"))
            {
                NextDenaturationTime = tag.GetDouble("NextDenaturationTime");
            }
            else if (tag.ContainsKey("LastDenaturationTime"))
            {
                // backwards compatibility
                double lastDenaturationTime = tag.GetDouble("LastDenaturationTime");

                NextDenaturationTime = lastDenaturationTime + DenaturationInterval;
            }
            else
            {
                // fallback
                NextDenaturationTime = CreationTime + DenaturationTime;
            }
        }

        public override void NetSend(BinaryWriter writer)
        {
            SendNetworkState(writer);
        }

        public override void NetReceive(BinaryReader reader)
        {
            ReceiveNetworkState(reader);
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            int insertIndex = 1;

            for (int i = 0; i < tooltips.Count; i++)
            {
                if (tooltips[i].Name == "ItemName")
                {
                    insertIndex = i + 1;
                    break;
                }
            }

            string descriptionKey;

            if (Effects.All(effect => effect.Positive))
            {
                descriptionKey =
                    "Mods.OddModName.Items.UnstableConcoctionPotion.Description.Unstable";
            }
            else if (Effects.Any(effect => effect.Positive))
            {
                descriptionKey =
                    "Mods.OddModName.Items.UnstableConcoctionPotion.Description.Tainted";
            }
            else
            {
                descriptionKey =
                    "Mods.OddModName.Items.UnstableConcoctionPotion.Description.Terrible";
            }

            tooltips.Insert(
                insertIndex++,
                new TooltipLine(Mod, "ConcoctionDescription", Language.GetTextValue(descriptionKey))
                {
                    OverrideColor = Color.LightGray,
                }
            );

            tooltips.Insert(
                insertIndex++,
                new TooltipLine(
                    Mod,
                    "ConcoctionEffectsHeader",
                    Language.GetTextValue(
                        "Mods.OddModName.Items.UnstableConcoctionPotion.EffectsHeader"
                    )
                )
                {
                    OverrideColor = Color.White,
                }
            );

            foreach (ConcoctionEffect effect in Effects)
            {
                string effectName = Lang.GetBuffName(effect.BuffType);

                TooltipLine effectLine = new TooltipLine(Mod, "ConcoctionEffect", $"  {effectName}")
                {
                    OverrideColor = effect.Positive ? Color.LightGreen : Color.LightCoral,
                };

                tooltips.Insert(insertIndex++, effectLine);
            }

            double currentTime = GetCurrentWorldTime();

            if (currentTime < CreationTime + DenaturationTime)
            {
                // Initial good period.
                double remaining = CreationTime + DenaturationTime - currentTime;

                tooltips.Insert(
                    insertIndex++,
                    new TooltipLine(
                        Mod,
                        "ConcoctionStability",
                        Language.GetTextValue(
                            "Mods.OddModName.Items.UnstableConcoctionPotion.Stability",
                            FormatTime(remaining)
                        )
                    )
                    {
                        OverrideColor = Color.LightGreen,
                    }
                );
            }
            else if (HasPositiveEffects)
            {
                // Initial period has ended; this is an ongoing denaturation interval.
                double remaining = Math.Max(0, NextDenaturationTime - currentTime);

                tooltips.Insert(
                    insertIndex++,
                    new TooltipLine(
                        Mod,
                        "ConcoctionStability",
                        Language.GetTextValue(
                            "Mods.OddModName.Items.UnstableConcoctionPotion.NextDenaturation",
                            FormatTime(remaining)
                        )
                    )
                    {
                        OverrideColor = Color.Orange,
                    }
                );
            }
            else
            {
                // No positive effects remain.
                tooltips.Insert(
                    insertIndex++,
                    new TooltipLine(
                        Mod,
                        "ConcoctionStability",
                        Language.GetTextValue(
                            "Mods.OddModName.Items.UnstableConcoctionPotion.FullyDenatured"
                        )
                    )
                    {
                        OverrideColor = Color.OrangeRed,
                    }
                );
            }
        }

        private double GetCurrentWorldTime()
        {
            return ConcoctionSystem.CurrentDay * 86400.0 + Main.time;
        }

        private static string FormatTime(double ticks)
        {
            int totalSeconds = Math.Max(0, (int)(ticks / 60));

            int hours = totalSeconds / 3600;
            int minutes = (totalSeconds % 3600) / 60;
            int seconds = totalSeconds % 60;

            if (hours > 0)
                return $"{hours}h {minutes}m";

            if (minutes > 0)
                return $"{minutes}m {seconds}s";

            return $"{seconds}s";
        }

        public bool Denature()
        {
            List<int> positiveIndices = new();

            for (int i = 0; i < Effects.Count; i++)
            {
                if (Effects[i].Positive)
                    positiveIndices.Add(i);
            }

            if (positiveIndices.Count == 0)
                return false;

            List<ConcoctionEffect> availableNegativeEffects = ConcoctionPool
                .Effects.Where(effect =>
                    !effect.Positive
                    && !Effects.Any(existing => existing.BuffType == effect.BuffType)
                )
                .ToList();

            if (availableNegativeEffects.Count == 0)
                return false;

            int effectIndex = positiveIndices[Main.rand.Next(positiveIndices.Count)];

            ConcoctionEffect replacement = availableNegativeEffects[
                Main.rand.Next(availableNegativeEffects.Count)
            ];

            Effects[effectIndex] = replacement;

            return true;
        }

        public bool TryDenature()
        {
            if (!HasPositiveEffects)
                return false;

            double currentTime = GetCurrentWorldTime();

            if (currentTime < NextDenaturationTime)
                return false;

            Console.WriteLine(
                $"[Concoction] DENATURE ATTEMPT: {currentTime} >= {NextDenaturationTime}"
            );

            bool result = Denature();

            Console.WriteLine($"[Concoction] DENATURE RESULT: {result}");

            if (!result)
                return false;

            NextDenaturationTime = currentTime + DenaturationInterval;

            Console.WriteLine("[Concoction] DENATURE SUCCESS");

            return true;
        }

        public override bool PreDrawInInventory(
            SpriteBatch spriteBatch,
            Vector2 position,
            Rectangle frame,
            Color drawColor,
            Color itemColor,
            Vector2 origin,
            float scale
        )
        {
            Texture2D texture = GetConcoctionTexture();

            if (texture == null)
                return true;

            spriteBatch.Draw(
                texture,
                position,
                null,
                drawColor,
                0f,
                texture.Size() / 2f,
                scale,
                SpriteEffects.None,
                0f
            );

            return false;
        }

        public override bool PreDrawInWorld(
            SpriteBatch spriteBatch,
            Color lightColor,
            Color alphaColor,
            ref float rotation,
            ref float scale,
            int whoAmI
        )
        {
            Texture2D texture = GetConcoctionTexture();

            if (texture == null)
                return true;

            spriteBatch.Draw(
                texture,
                Item.Center - Main.screenPosition,
                null,
                lightColor,
                rotation,
                texture.Size() / 2f,
                scale,
                SpriteEffects.None,
                0f
            );

            return false;
        }

        private Texture2D GetConcoctionTexture()
        {
            if (Effects.Count == 0 || Effects.All(e => e.Positive))
            {
                return ModContent
                    .Request<Texture2D>(
                        "OddModName/Content/Items/Consumables/Potions/UnstableConcoctionPotion"
                    )
                    .Value;
            }

            if (Effects.Any(e => e.Positive))
            {
                return ModContent
                    .Request<Texture2D>(
                        "OddModName/Content/Items/Consumables/Potions/TerribleConcoctionPotion"
                    )
                    .Value;
            }

            return ModContent
                .Request<Texture2D>(
                    "OddModName/Content/Items/Consumables/Potions/TaintedConcoctionPotion"
                )
                .Value;
        }

        public void SendNetworkState(BinaryWriter writer)
        {
            writer.Write(CreationTime);
            writer.Write(NextDenaturationTime);

            writer.Write((byte)Effects.Count);

            foreach (ConcoctionEffect effect in Effects)
            {
                writer.Write(effect.BuffType);
                writer.Write(effect.Duration);
                writer.Write(effect.Positive);
                writer.Write(effect.PointCost);
            }
        }

        public void ReceiveNetworkState(BinaryReader reader)
        {
            CreationTime = reader.ReadDouble();
            NextDenaturationTime = reader.ReadDouble();

            Effects.Clear();

            int effectCount = reader.ReadByte();

            for (int i = 0; i < effectCount; i++)
            {
                Effects.Add(
                    new ConcoctionEffect(
                        reader.ReadInt32(),
                        reader.ReadInt32(),
                        reader.ReadBoolean(),
                        reader.ReadInt32()
                    )
                );
            }
        }
    }
}
