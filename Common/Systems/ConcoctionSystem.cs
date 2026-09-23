using System.IO;
using OddModName.Content.Items.Consumables.Potions;
using OddModName.Networking.Packets;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace OddModName.Common.Systems
{
    public class ConcoctionSystem : ModSystem
    {
        public static int CurrentDay { get; private set; }

        private bool wasDayTime;

        public override void OnWorldLoad()
        {
            CurrentDay = 0;
            wasDayTime = Main.dayTime;
        }

        public override void OnWorldUnload()
        {
            CurrentDay = 0;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            tag["ConcoctionDay"] = CurrentDay;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            CurrentDay = tag.GetInt("ConcoctionDay");
        }

        public override void NetSend(BinaryWriter writer)
        {
            writer.Write(CurrentDay);
        }

        public override void NetReceive(BinaryReader reader)
        {
            CurrentDay = reader.ReadInt32();
        }

        public override void PostUpdateWorld()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            if (!wasDayTime && Main.dayTime)
                CurrentDay++;

            wasDayTime = Main.dayTime;

            foreach (Player player in Main.player)
            {
                if (!player.active)
                    continue;

                for (int i = 0; i < player.inventory.Length; i++)
                {
                    Item item = player.inventory[i];

                    if (item.IsAir)
                        continue;

                    if (item.ModItem is not UnstableConcoctionPotion potion)
                        continue;

                    if (!potion.TryDenature())
                        continue;

                    if (Main.netMode == NetmodeID.Server)
                    {
                        ConcoctionSyncPacket.Send(player, i, potion);
                    }
                }
            }
        }
    }
}
