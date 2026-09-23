using System.IO;
using OddModName.Networking;
using Terraria.ModLoader;

namespace OddModName
{
    public class OddModName : Mod
    {
        public override void HandlePacket(BinaryReader reader, int whoAmI)
        {
            OddModNameNetworking.HandlePacket(reader, whoAmI);
        }
    }
}
