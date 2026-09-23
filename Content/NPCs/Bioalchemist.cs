using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OddModName.Common.Players;
using OddModName.Common.Systems;
using OddModName.Content.Achievements;
using OddModName.Content.Concoctions;
using OddModName.Content.Items.Consumables.Potions;
using OddModName.Content.Items.Materials;
using OddModName.Content.Projectiles;
using OddModName.Networking.Packets;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.GameContent.Personalities;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace OddModName.Content.NPCs
{
    [AutoloadHead]
    public class Bioalchemist : ModNPC
    {
        public const string ShopName = "Shop";
        public int NumberOfTimesTalkedTo = 0;

        private static int ShimmerHeadIndex;
        private static Profiles.StackedNPCProfile NPCProfile;

        private bool infusionConversationActive;

        private enum TraumaLevel
        {
            Normal,
            Scared,
            Miffed,
            Panicked,
            Irritated,
            Paranoid,
            Irate,
        }

        // Sets a unique message when the NPC dies.
        // See also NPCID.Sets.IsTownChild if you just want the message used by Angler and Princess.
        // See ModifyDeathMessage() way below for more details
        public override LocalizedText DeathMessage => this.GetLocalization("DeathMessage");

        public override void Load()
        {
            // Adds our Shimmer Head to the NPCHeadLoader.
            ShimmerHeadIndex = Mod.AddNPCHeadTexture(Type, Texture + "_Shimmer_Head");
        }

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 25; // The total amount of frames the NPC has

            NPCID.Sets.ExtraFramesCount[Type] = 9; // Generally for Town NPCs, but this is how the NPC does extra things such as sitting in a chair and talking to other NPCs. This is the remaining frames after the walking frames.
            NPCID.Sets.AttackFrameCount[Type] = 4; // The amount of frames in the attacking animation.
            NPCID.Sets.DangerDetectRange[Type] = 700; // The amount of pixels away from the center of the NPC that it tries to attack enemies.
            NPCID.Sets.AttackType[Type] = 1; // The type of attack the Town NPC performs. 0 = throwing, 1 = shooting, 2 = magic, 3 = melee
            NPCID.Sets.AttackTime[Type] = 30; // The amount of time it takes for the NPC's attack animation to be over once it starts.
            NPCID.Sets.AttackAverageChance[Type] = 30; // The denominator for the chance for a Town NPC to attack. Lower numbers make the Town NPC appear more aggressive.
            NPCID.Sets.HatOffsetY[Type] = 4; // For when a party is active, the party hat spawns at a Y offset.
            NPCID.Sets.ShimmerTownTransform[Type] = true; // This set says that the Town NPC has a Shimmered form. Otherwise, the Town NPC will become transparent when touching Shimmer like other enemies.

            // Influences how the NPC looks in the Bestiary
            NPCID.Sets.NPCBestiaryDrawModifiers drawModifiers =
                new NPCID.Sets.NPCBestiaryDrawModifiers()
                {
                    Velocity = 1f, // Draws the NPC in the bestiary as if its walking +1 tiles in the x direction
                    Direction = 1, // -1 is left and 1 is right. NPCs are drawn facing the left by default but ExamplePerson will be drawn facing the right
                    // Rotation = MathHelper.ToRadians(180) // You can also change the rotation of an NPC. Rotation is measured in radians
                    // If you want to see an example of manually modifying these when the NPC is drawn, see PreDraw
                };

            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, drawModifiers);

            // Set biome and neighbor preferences with the NPCHappiness hook. You can add happiness text and remarks with localization (See an example in ExampleMod/Localization/en-US.lang).
            // NOTE: The following code uses chaining - a style that works due to the fact that the SetXAffection methods return the same NPCHappiness instance they're called on.
            NPC.Happiness.SetBiomeAffection<ForestBiome>(AffectionLevel.Like)
                .SetBiomeAffection<UndergroundBiome>(AffectionLevel.Hate)
                .SetBiomeAffection<HallowBiome>(AffectionLevel.Dislike)
                .SetBiomeAffection<OceanBiome>(AffectionLevel.Love)
                .SetBiomeAffection<SnowBiome>(AffectionLevel.Love)
                .SetBiomeAffection<DesertBiome>(AffectionLevel.Dislike)
                .SetBiomeAffection<MushroomBiome>(AffectionLevel.Hate)
                .SetBiomeAffection<JungleBiome>(AffectionLevel.Like)
                .SetNPCAffection(NPCID.Steampunker, AffectionLevel.Love)
                .SetNPCAffection(NPCID.GoblinTinkerer, AffectionLevel.Like)
                .SetNPCAffection(NPCID.ArmsDealer, AffectionLevel.Dislike)
                .SetNPCAffection(NPCID.Demolitionist, AffectionLevel.Hate)
                .SetNPCAffection(NPCID.BestiaryGirl, AffectionLevel.Like)
                .SetNPCAffection(NPCID.PartyGirl, AffectionLevel.Dislike)
                .SetNPCAffection(NPCID.Wizard, AffectionLevel.Hate)
                .SetNPCAffection(NPCID.Dryad, AffectionLevel.Love);

            // This creates a "profile" for ExamplePerson, which allows for different textures during a party and/or while the NPC is shimmered.
            NPCProfile = new Profiles.StackedNPCProfile(
                new Profiles.DefaultNPCProfile(
                    Texture,
                    NPCHeadLoader.GetHeadSlot(HeadTexture),
                    Texture + "_Party"
                ),
                new Profiles.DefaultNPCProfile(
                    Texture + "_Shimmer",
                    ShimmerHeadIndex,
                    Texture + "_Shimmer_Party"
                )
            );

            ContentSamples.NpcBestiaryRarityStars[Type] = 4; // We can override the default bestiary star count calculation by setting this.
        }

        public override void SetDefaults()
        {
            NPC.townNPC = true; // Sets NPC to be a Town NPC
            NPC.friendly = true; // The NPC will not attack player
            NPC.width = 18; // The width of the hitbox (hurtbox)
            NPC.height = 40; // The height of the hitbox (hurtbox)
            NPC.aiStyle = NPCAIStyleID.Passive; // Copies the AI of passive NPCs. This is AI Style 7.
            NPC.damage = 10; // This is the amount of damage the NPC will deal as contact damage. This is NOT the damage dealt by the Town NPC's attack.
            NPC.defense = 10; // All vanilla Town NPCs have a base defense of 15. This will increases as more bosses are defeated.
            NPC.lifeMax = 150; // All vanilla Town NPCs have 250 HP.
            NPC.HitSound = SoundID.NPCHit1; // The sound that is played when the NPC takes damage.
            NPC.DeathSound = SoundID.Item62; // The sound that is played with the NPC dies.
            NPC.knockBackResist = 0.5f; // All vanilla Town NPCs have 50% knockback resistance. Think of this more as knockback susceptibility. 1f = 100% knockback taken, 0f = 0% knockback taken.

            AnimationType = NPCID.Guide; // Sets the animation style to follow the animation of your chosen vanilla Town NPC.
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange([
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Surface,
                new FlavorTextBestiaryInfoElement("Mods.OddModName.Bestiary.Bioalchemist_1"),
            ]);
        }

        private string GetEscapeText(TraumaLevel level)
        {
            int min;
            int max;

            switch (level)
            {
                case TraumaLevel.Irate:
                    min = 9;
                    max = 12;
                    break;

                case TraumaLevel.Paranoid:
                    min = 7;
                    max = 12;
                    break;

                case TraumaLevel.Irritated:
                case TraumaLevel.Panicked:
                    min = 5;
                    max = 10;
                    break;

                case TraumaLevel.Miffed:
                case TraumaLevel.Scared:
                    min = 1;
                    max = 7;
                    break;

                default:
                    min = 1;
                    max = 4;
                    break;
            }

            return $"EscapeText{Main.rand.Next(min, max + 1)}";
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life > 0 || Main.dedServ)
                return;

            int playerFlees = 0;

            if (NPC.lastInteraction != 255)
            {
                Player player = Main.player[NPC.lastInteraction];

                playerFlees = player.GetModPlayer<BioalchemistStatsPlayer>().TimesFledToPlayers;
            }

            BioalchemistTraumaSystem trauma = ModContent.GetInstance<BioalchemistTraumaSystem>();

            TraumaLevel traumaLevel = GetTraumaLevel(playerFlees, trauma.TimesFledToEnvironment);

            string textKey = GetEscapeText(traumaLevel);

            CombatText.NewText(
                NPC.getRect(),
                Color.LightGreen,
                Language.GetTextValue($"Mods.OddModName.Dialogue.Bioalchemist.{textKey}"),
                dramatic: true
            );

            SoundEngine.PlaySound(SoundID.Item14 with { Pitch = 0.2f, Volume = 0.8f }, NPC.Center);

            for (int i = 0; i < 12; i++)
            {
                Vector2 speed = Main.rand.NextVector2Unit() * Main.rand.NextFloat(4f, 7f);
                Dust ring = Dust.NewDustPerfect(
                    NPC.Center,
                    DustID.Torch,
                    speed,
                    50,
                    Color.Orange,
                    1.8f
                );
                ring.noGravity = true;
            }

            for (int i = 0; i < 40; i++)
            {
                Vector2 velocity = Main.rand.NextVector2Circular(4f, 2f);
                int dustType = Main.rand.NextBool() ? DustID.Smoke : DustID.Cloud;

                Dust dust = Dust.NewDustPerfect(
                    NPC.Center + Main.rand.NextVector2Circular(12f, 12f),
                    dustType,
                    velocity,
                    120,
                    Color.DarkSlateGray,
                    Main.rand.NextFloat(1.8f, 2.8f)
                );

                dust.noGravity = true;
                dust.velocity *= 0.8f;
                dust.fadeIn = Main.rand.NextFloat(1.2f, 1.8f);
            }

            for (int i = 0; i < 20; i++)
            {
                Vector2 velocity = Main.rand.NextVector2Unit() * Main.rand.NextFloat(3f, 9f);
                Color magicColor = Main.rand.NextBool() ? Color.LimeGreen : Color.MediumPurple;

                Dust spark = Dust.NewDustPerfect(
                    NPC.Center,
                    DustID.Electric,
                    velocity,
                    0,
                    magicColor,
                    Main.rand.NextFloat(0.8f, 1.3f)
                );

                spark.noGravity = true;
                spark.velocity *= 0.9f;
            }
        }

        public override void OnKill()
        {
            if (NPC.lastInteraction != 255)
            {
                Player player = Main.player[NPC.lastInteraction];

                player.GetModPlayer<BioalchemistStatsPlayer>().TimesFledToPlayers++;
            }
            else
            {
                ModContent.GetInstance<BioalchemistTraumaSystem>().TimesFledToEnvironment++;
            }

            // 1 in 10 chance to drop a Gender Change Potion
            if (Main.rand.NextBool(10))
            {
                // Spawns the physical item popping out of the smoke
                int itemIndex = Item.NewItem(
                    NPC.GetSource_Death(),
                    NPC.getRect(),
                    ItemID.GenderChangePotion
                );

                // Give it a frantic fling velocity so it flies out of the smoke
                if (Main.item.IndexInRange(itemIndex))
                {
                    Main.item[itemIndex].velocity = new Vector2(
                        Main.rand.NextFloat(-4f, 4f),
                        Main.rand.NextFloat(-6f, -3f)
                    );
                }
            }

            base.OnKill();
        }

        public override void OnSpawn(IEntitySource source)
        {
            if (source is EntitySource_SpawnNPC)
            {
                // A TownNPC is "unlocked" once it successfully spawns into the world.
                TownNPCRespawnSystem.unlockedBioalchemistSpawn = true;
            }
        }

        public override bool CanTownNPCSpawn(int numTownNPCs)
        { // Requirements for the town NPC to spawn.
            if (TownNPCRespawnSystem.unlockedBioalchemistSpawn)
            {
                // If NPC has spawned in this world before, we don't require the user satisfying the inventory conditions for a respawn.
                return true;
            }

            //foreach (var player in Main.ActivePlayers)
            //{
            //    // Player has to have either an ExampleItem or an ExampleBlock in order for the NPC to spawn
            //    if (player.inventory.Any(item => item.type == ModContent.ItemType<PetrolithicShard>())
            //    {
            //        return true;
            //    }
            //}

            return NPC.downedBoss2 && NPC.AnyNPCs(NPCID.Dryad);
        }

        public override ITownNPCProfile TownNPCProfile()
        {
            return NPCProfile;
        }

        public override List<string> SetNPCNameList()
        {
            return new List<string>() { "Kjaro" };
        }

        private void AddDialogueGroup(
            WeightedRandom<string> chat,
            string groupName,
            int count,
            double weight = 1.0
        )
        {
            for (int i = 1; i <= count; i++)
            {
                string key = $"Mods.OddModName.Dialogue.Bioalchemist.{groupName}{i}";
                chat.Add(Language.GetTextValue(key), weight);
            }
        }

        private TraumaLevel GetTraumaLevel(int playerFlees, int environmentFlees)
        {
            int totalFlees = playerFlees + environmentFlees;

            if (playerFlees >= 15)
                return TraumaLevel.Irate;

            if (totalFlees >= 10)
                return TraumaLevel.Paranoid;

            if (playerFlees >= 6)
                return TraumaLevel.Irritated;

            if (environmentFlees >= 6)
                return TraumaLevel.Panicked;

            if (playerFlees >= 1)
                return TraumaLevel.Miffed;

            if (environmentFlees >= 1)
                return TraumaLevel.Scared;

            return TraumaLevel.Normal;
        }

        private bool IsSeverelyTraumatized(TraumaLevel level)
        {
            return level
                is TraumaLevel.Panicked
                    or TraumaLevel.Irritated
                    or TraumaLevel.Paranoid
                    or TraumaLevel.Irate;
        }

        private double GetStandardDialogueWeight(TraumaLevel level)
        {
            return level switch
            {
                TraumaLevel.Normal => 1.0,
                TraumaLevel.Scared => 0.8,
                TraumaLevel.Miffed => 0.6,
                TraumaLevel.Panicked => 0.25,
                TraumaLevel.Irritated => 0.15,
                TraumaLevel.Paranoid => 0.05,
                TraumaLevel.Irate => 0.0,
                _ => 1.0,
            };
        }

        private double GetSpecialDialogueWeight(TraumaLevel level)
        {
            return level switch
            {
                TraumaLevel.Normal => 0.5,
                TraumaLevel.Scared => 0.4,
                TraumaLevel.Miffed => 0.3,
                _ => 0.5,
            };
        }

        private double GetRareDialogueWeight(TraumaLevel level)
        {
            return level switch
            {
                TraumaLevel.Normal => 0.1,
                TraumaLevel.Scared => 0.075,
                TraumaLevel.Miffed => 0.05,
                _ => 0.1,
            };
        }

        private double GetNPCDialogueChance(TraumaLevel level)
        {
            return level switch
            {
                TraumaLevel.Normal => 0.25,
                TraumaLevel.Scared => 0.18,
                TraumaLevel.Miffed => 0.12,
                TraumaLevel.Panicked => 0.05,
                TraumaLevel.Irritated => 0.02,
                TraumaLevel.Paranoid => 0.005,
                TraumaLevel.Irate => 0.0,
                _ => 0.25,
            };
        }

        public override string GetChat()
        {
            Player player = Main.LocalPlayer;

            BioalchemistStatsPlayer stats = player.GetModPlayer<BioalchemistStatsPlayer>();

            BioalchemistTraumaSystem trauma = ModContent.GetInstance<BioalchemistTraumaSystem>();

            int fleePlayerCount = stats.TimesFledToPlayers;
            int fleeEnvironmentCount = trauma.TimesFledToEnvironment;

            TraumaLevel traumaLevel = GetTraumaLevel(fleePlayerCount, fleeEnvironmentCount);

            bool severelyTraumatized = IsSeverelyTraumatized(traumaLevel);

            double standardWeight = GetStandardDialogueWeight(traumaLevel);
            double specialWeight = GetSpecialDialogueWeight(traumaLevel);
            double rareWeight = GetRareDialogueWeight(traumaLevel);

            double npcDialogueChance = GetNPCDialogueChance(traumaLevel);

            WeightedRandom<string> chat = new WeightedRandom<string>();
            if (!severelyTraumatized)
            {
                int partyGirl = NPC.FindFirstNPC(NPCID.PartyGirl);
                if (partyGirl >= 0 && Main.rand.NextBool(4))
                {
                    chat.Add(
                        Language.GetTextValue(
                            "Mods.OddModName.Dialogue.Bioalchemist.PartyGirlDialogue",
                            Main.npc[partyGirl].GivenName
                        ),
                        npcDialogueChance
                    );
                }

                int bestiaryGirl = NPC.FindFirstNPC(NPCID.BestiaryGirl);
                if (bestiaryGirl >= 0 && Main.rand.NextBool(4))
                {
                    chat.Add(
                        Language.GetTextValue(
                            "Mods.OddModName.Dialogue.Bioalchemist.BestiaryGirlDialogue",
                            Main.npc[bestiaryGirl].GivenName
                        ),
                        npcDialogueChance
                    );
                }

                int dryad = NPC.FindFirstNPC(NPCID.Dryad);
                if (dryad >= 0 && Main.rand.NextBool(4))
                {
                    chat.Add(
                        Language.GetTextValue(
                            "Mods.OddModName.Dialogue.Bioalchemist.DryadDialogue",
                            Main.npc[dryad].GivenName
                        ),
                        npcDialogueChance
                    );
                }

                int steampunker = NPC.FindFirstNPC(NPCID.Steampunker);
                if (steampunker >= 0 && Main.rand.NextBool(4))
                {
                    chat.Add(
                        Language.GetTextValue(
                            "Mods.OddModName.Dialogue.Bioalchemist.SteampunkerDialogue",
                            Main.npc[steampunker].GivenName
                        ),
                        npcDialogueChance
                    );
                }

                int witchDoctor = NPC.FindFirstNPC(NPCID.WitchDoctor);
                if (witchDoctor >= 0 && Main.rand.NextBool(4))
                {
                    chat.Add(
                        Language.GetTextValue(
                            "Mods.OddModName.Dialogue.Bioalchemist.WitchDoctorDialogue",
                            Main.npc[witchDoctor].GivenName
                        ),
                        npcDialogueChance
                    );
                }

                int goblinTinkerer = NPC.FindFirstNPC(NPCID.GoblinTinkerer);
                if (goblinTinkerer >= 0 && Main.rand.NextBool(4))
                {
                    chat.Add(
                        Language.GetTextValue(
                            "Mods.OddModName.Dialogue.Bioalchemist.GoblinTinkererDialogue",
                            Main.npc[goblinTinkerer].GivenName
                        ),
                        npcDialogueChance
                    );
                }

                int guide = NPC.FindFirstNPC(NPCID.Guide);
                if (guide >= 0 && Main.rand.NextBool(4))
                {
                    chat.Add(
                        Language.GetTextValue(
                            "Mods.OddModName.Dialogue.Bioalchemist.GuideDialogue",
                            Main.npc[guide].GivenName
                        ),
                        npcDialogueChance
                    );
                }

                int armsDealer = NPC.FindFirstNPC(NPCID.ArmsDealer);
                if (armsDealer >= 0 && Main.rand.NextBool(4))
                {
                    chat.Add(
                        Language.GetTextValue(
                            "Mods.OddModName.Dialogue.Bioalchemist.ArmsDealerDialogue",
                            Main.npc[armsDealer].GivenName
                        ),
                        npcDialogueChance
                    );
                }

                int demolitionist = NPC.FindFirstNPC(NPCID.Demolitionist);
                if (demolitionist >= 0 && Main.rand.NextBool(4))
                {
                    chat.Add(
                        Language.GetTextValue(
                            "Mods.OddModName.Dialogue.Bioalchemist.DemolitionistDialogue",
                            Main.npc[demolitionist].GivenName
                        ),
                        npcDialogueChance
                    );
                }

                int wizard = NPC.FindFirstNPC(NPCID.Wizard);
                if (wizard >= 0 && Main.rand.NextBool(4))
                {
                    chat.Add(
                        Language.GetTextValue(
                            "Mods.OddModName.Dialogue.Bioalchemist.WizardDialogue",
                            Main.npc[wizard].GivenName
                        ),
                        npcDialogueChance
                    );
                }

                int nurse = NPC.FindFirstNPC(NPCID.Nurse);
                if (nurse >= 0 && Main.rand.NextBool(4))
                {
                    chat.Add(
                        Language.GetTextValue(
                            "Mods.OddModName.Dialogue.Bioalchemist.NurseDialogue",
                            Main.npc[nurse].GivenName
                        ),
                        npcDialogueChance
                    );
                }

                int cyborg = NPC.FindFirstNPC(NPCID.Cyborg);
                if (cyborg >= 0 && Main.rand.NextBool(4))
                {
                    chat.Add(
                        Language.GetTextValue(
                            "Mods.OddModName.Dialogue.Bioalchemist.CyborgDialogue",
                            Main.npc[cyborg].GivenName
                        ),
                        npcDialogueChance
                    );
                }

                // House-specific dialogue
                if (HouseHasTile(TileID.AlchemyTable))
                {
                    ModContent.GetInstance<ValuedBenefactor>().AlchemyTableAcquired.Complete();
                    AddDialogueGroup(chat, "AlchemyTableDialogue", 5, specialWeight);
                }
                else if (HouseHasTile(TileID.Bottles))
                {
                    AddDialogueGroup(chat, "BottleDialogue", 5, specialWeight);
                }

                if (HouseHasTile(TileID.PoopBlock))
                {
                    ModContent.GetInstance<NotSoValued>().PoopAcquired.Complete();
                    AddDialogueGroup(chat, "PoopDialogue", 9, specialWeight);
                    chat.Add(
                        Language.GetTextValue(
                            "Mods.OddModName.Dialogue.Bioalchemist.PoopDialogueRare1"
                        ),
                        0.01 * specialWeight
                    );
                }
            }

            // General dialogue

            switch (traumaLevel)
            {
                case TraumaLevel.Irate:
                    AddDialogueGroup(chat, "IrateDialogue", 12);
                    break;

                case TraumaLevel.Paranoid:
                    AddDialogueGroup(chat, "ParanoidDialogue", 12);
                    break;

                case TraumaLevel.Irritated:
                    AddDialogueGroup(chat, "IrritatedDialogue", 12);
                    break;

                case TraumaLevel.Panicked:
                    AddDialogueGroup(chat, "PanickedDialogue", 12);
                    break;

                case TraumaLevel.Miffed:
                    AddDialogueGroup(chat, "MiffedDialogue", 12);
                    break;

                case TraumaLevel.Scared:
                    AddDialogueGroup(chat, "ScaredDialogue", 12);
                    break;

                default:
                    AddDialogueGroup(chat, "StandardDialogue", 12, standardWeight);
                    break;
            }

            if (!severelyTraumatized && fleePlayerCount <= 10)
            {
                AddDialogueGroup(chat, "RareDialogue", 8, rareWeight);
                AddDialogueGroup(chat, "ShyDialogue", 5, specialWeight);
                AddDialogueGroup(chat, "HomelandDialogue", 5, specialWeight);
                AddDialogueGroup(chat, "PlayerDialogue", 7, specialWeight);
                AddDialogueGroup(chat, "PotionDialogue", 8, specialWeight);
            }

            NumberOfTimesTalkedTo++;

            if (NumberOfTimesTalkedTo >= 10 && !severelyTraumatized)
            {
                chat.Add(Language.GetTextValue("Mods.OddModName.Dialogue.Bioalchemist.TalkALot"));
            }

            string chosenChat = chat;

            return chosenChat;
        }

        public void HoldForInfusionUI(Player player)
        {
            infusionConversationActive = true;

            NPC.velocity = Vector2.Zero;
            NPC.direction = player.Center.X >= NPC.Center.X ? 1 : -1;
            NPC.spriteDirection = NPC.direction;
        }

        public void StopHoldingForInfusionUI()
        {
            infusionConversationActive = false;
        }

        public override bool PreAI()
        {
            if (infusionConversationActive)
            {
                NPC.velocity = Vector2.Zero;

                return false;
            }

            return true;
        }

        public override void SetChatButtons(ref string button, ref string button2)
        {
            //button = Language.GetTextValue("LegacyInterface.28");
            button = "Infusions";
            button2 = "Concoct";
        }

        public override void OnChatButtonClicked(bool firstButton, ref string shopName)
        {
            if (firstButton)
            {
                infusionConversationActive = true;

                NPC.velocity.X = 0f;
                NPC.direction = Main.LocalPlayer.Center.X < NPC.Center.X ? -1 : 1;

                ModContent.GetInstance<InfusionUISystem>().ShowUI();
                return;
            }

            // multiplayer
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                ConcoctionRequestPacket.Send(NPC.whoAmI);
                return;
            }

            // singleplayer
            GiveConcoction(Main.LocalPlayer);
        }

        public void GiveConcoction(Player player)
        {
            BioalchemistStatsPlayer concoctionPlayer =
                player.GetModPlayer<BioalchemistStatsPlayer>();

            BioalchemistTraumaSystem trauma = ModContent.GetInstance<BioalchemistTraumaSystem>();

            int fleePlayerCount = concoctionPlayer.TimesFledToPlayers;
            int fleeEnvironmentCount = trauma.TimesFledToEnvironment;

            TraumaLevel traumaLevel = GetTraumaLevel(fleePlayerCount, fleeEnvironmentCount);

            string dialogueKey;

            if (concoctionPlayer.LastConcoctionDay == ConcoctionSystem.CurrentDay)
            {
                dialogueKey = IsSeverelyTraumatized(traumaLevel)
                    ? "Mods.OddModName.Dialogue.Bioalchemist.ConcoctDialogueExhaustedStressed"
                    : "Mods.OddModName.Dialogue.Bioalchemist.ConcoctDialogueExhausted";

                SendConcoctionDialogue(player, dialogueKey);
                return;
            }

            concoctionPlayer.LastConcoctionDay = ConcoctionSystem.CurrentDay;

            // only +ves
            List<ConcoctionEffect> availableEffects = ConcoctionPool
                .Effects.Where(effect => effect.Positive)
                .ToList();

            List<ConcoctionEffect> chosenEffects = new();

            for (int i = 0; i < 3 && availableEffects.Count > 0; i++)
            {
                int index = Main.rand.Next(availableEffects.Count);

                chosenEffects.Add(availableEffects[index]);

                // no dupes.
                availableEffects.RemoveAt(index);
            }

            // create potion
            int itemIndex = Item.NewItem(
                player.GetSource_Misc("BioalchemistConcoction"),
                player.Hitbox,
                ModContent.ItemType<UnstableConcoctionPotion>()
            );

            if (Main.item.IndexInRange(itemIndex))
            {
                Item item = Main.item[itemIndex];

                if (item.ModItem is UnstableConcoctionPotion potion)
                {
                    potion.Effects = chosenEffects;

                    potion.CreationTime = ConcoctionSystem.CurrentDay * 86400.0 + Main.time;

                    potion.NextDenaturationTime =
                        potion.CreationTime + UnstableConcoctionPotion.DenaturationTime;
                }

                if (Main.netMode == NetmodeID.Server)
                {
                    NetMessage.SendData(MessageID.SyncItem, -1, -1, null, itemIndex);
                }
            }

            dialogueKey = IsSeverelyTraumatized(traumaLevel)
                ? "Mods.OddModName.Dialogue.Bioalchemist.ConcoctionProvidedStressed"
                : "Mods.OddModName.Dialogue.Bioalchemist.ConcoctionProvided";

            SendConcoctionDialogue(player, dialogueKey);
        }

        private void SendConcoctionDialogue(Player player, string dialogueKey)
        {
            ConcoctionDialoguePacket.Send(player, dialogueKey);
        }

        private bool HouseHasTile(int tileType)
        {
            if (NPC.homeTileX <= 0 || NPC.homeTileY <= 0)
                return false;

            // Terraria's housing system stores the NPC's home tile,
            // so search a reasonable area around it.
            const int searchRadius = 15;

            int left = Math.Max(0, NPC.homeTileX - searchRadius);
            int right = Math.Min(Main.maxTilesX - 1, NPC.homeTileX + searchRadius);
            int top = Math.Max(0, NPC.homeTileY - searchRadius);
            int bottom = Math.Min(Main.maxTilesY - 1, NPC.homeTileY + searchRadius);

            for (int x = left; x <= right; x++)
            {
                for (int y = top; y <= bottom; y++)
                {
                    Tile tile = Framing.GetTileSafely(x, y);

                    if (tile.HasTile && tile.TileType == tileType)
                        return true;
                }
            }

            return false;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<PetrolithicShard>(), 1, 1, 5));
            LeadingConditionRule preHardmodeRule = new LeadingConditionRule(
                new Conditions.IsPreHardmode()
            );
            preHardmodeRule.OnSuccess(
                ItemDropRule.OneFromOptions(
                    1,
                    ItemID.SandstorminaBottle,
                    ItemID.TsunamiInABottle,
                    ItemID.CloudinaBottle,
                    ItemID.BlizzardinaBottle
                )
            );
            npcLoot.Add(preHardmodeRule);
            LeadingConditionRule allMechsDownedRule = new LeadingConditionRule(
                new Conditions.DownedAllMechBosses()
            );
            allMechsDownedRule.OnSuccess(ItemDropRule.Common(ItemID.ToxicFlask, 3));
            npcLoot.Add(allMechsDownedRule);
            LeadingConditionRule planteraRule = new LeadingConditionRule(
                new Conditions.DownedPlantera()
            );
            planteraRule.OnSuccess(ItemDropRule.Common(ItemID.LifeFruit, 10, 1, 2));
            planteraRule.OnSuccess(ItemDropRule.Common(ItemID.VialofVenom, 2, 10, 15));
            npcLoot.Add(planteraRule);
        }

        public override void TownNPCAttackProj(ref int projType, ref int attackDelay)
        {
            projType = ModContent.ProjectileType<TwotapSlug>();
            attackDelay = 1;
        }

        public override void TownNPCAttackProjSpeed(
            ref float multiplier,
            ref float gravityCorrection,
            ref float randomOffset
        )
        {
            multiplier = 16f;
            randomOffset = 0.01f;
        }

        public override void DrawTownAttackGun(
            ref Texture2D item,
            ref Rectangle itemFrame,
            ref float scale,
            ref int horizontalHoldoutOffset
        )
        {
            Main.GetItemDrawFrame(
                ItemID.Gatligator,
                out Texture2D itemTexture2,
                out Rectangle itemRectangle2
            );
            item = itemTexture2;
            itemFrame = itemRectangle2;
            scale = 0.75f;
        }

        public override void TownNPCAttackShoot(ref bool inBetweenShots)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            // Get enemy target position safely
            Vector2 targetCenter = NPC.GetTargetData().Center;
            if (targetCenter == Vector2.Zero)
                return;

            Vector2 baseVelocity = NPC.DirectionTo(targetCenter) * 16f;

            // Tight angles in degrees: Left (-0.3°), Center (0°), Right (+0.3°)
            float[] spreads = { -0.3f, 0f, 0.3f };

            foreach (float spreadDeg in spreads)
            {
                float spreadRad = MathHelper.ToRadians(spreadDeg);

                Projectile.NewProjectile(
                    NPC.GetSource_FromAI(),
                    NPC.Center,
                    baseVelocity.RotatedBy(spreadRad),
                    ModContent.ProjectileType<TwotapSlug>(),
                    NPC.damage,
                    4f,
                    Main.myPlayer
                );
            }

            // Single bang for the triple shot
            SoundEngine.PlaySound(SoundID.Item40, NPC.Center);

            // Tell tModLoader the volley is finished so it doesn't repeat next frame
            inBetweenShots = true;
        }

        public override void TownNPCAttackCooldown(ref int cooldown, ref int randExtraCooldown)
        {
            cooldown = 20; // Pauses briefly after the burst
            randExtraCooldown = 60;
        }

        public override void TownNPCAttackStrength(ref int damage, ref float knockback)
        {
            damage = 33;
            knockback = 4f;
        }
    }
}
