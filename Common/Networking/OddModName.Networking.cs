using System;
using System.IO;
using OddModName.Networking.Handlers;
using Terraria.ModLoader;

namespace OddModName.Networking
{
    public static class OddModNameNetworking
    {
        public static void HandlePacket(BinaryReader reader, int whoAmI)
        {
            Console.WriteLine($"[OddModName] Packet received: whoAmI={whoAmI}");

            PacketType packetType = (PacketType)reader.ReadByte();

            Console.WriteLine($"[OddModName] Packet type: {packetType}");

            switch (packetType)
            {
                case PacketType.ConcoctionRequest:
                    ConcoctionRequestHandler.Handle(reader, whoAmI);
                    break;

                case PacketType.ConcoctionDialogue:
                    ConcoctionDialogueHandler.Handle(reader, whoAmI);
                    break;

                case PacketType.SyncConcoction:
                    ConcoctionSyncHandler.Handle(reader, whoAmI);
                    break;

                case PacketType.SyncTinSwords:
                    TinSwordStateHandler.Handle(reader, whoAmI);
                    break;

                case PacketType.LeadDownslamStart:
                    Console.WriteLine(
                        $"[OddModName] LeadDownslamStart packet received from {whoAmI}"
                    );
                    LeadDownslamStartHandler.Handle(reader, whoAmI);
                    break;

                case PacketType.LeadDownslamImpactFX:
                    LeadDownslamImpactFXHandler.Handle(reader, whoAmI);
                    break;

                case PacketType.GoldRamStart:
                    GoldRamStartHandler.Handle(reader, whoAmI);
                    break;

                case PacketType.GoldRamStartFX:
                    GoldRamStartFXHandler.Handle(reader, whoAmI);
                    break;
            }
        }

        public static ModPacket CreatePacket(PacketType packetType)
        {
            ModPacket packet = ModContent.GetInstance<OddModName>().GetPacket();

            packet.Write((byte)packetType);

            return packet;
        }
    }
}
