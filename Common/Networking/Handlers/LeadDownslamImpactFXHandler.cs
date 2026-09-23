using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace OddModName.Networking.Handlers
{
    public static class LeadDownslamImpactFXHandler
    {
        public static void Handle(BinaryReader reader, int whoAmI)
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
                return;

            Vector2 position = new Vector2(reader.ReadSingle(), reader.ReadSingle());

            SpawnFX(position);
        }

        public static void SpawnFX(Vector2 position)
        {
            SoundEngine.PlaySound(SoundID.Item14, position);

            Vector2 origin = position + new Vector2(0f, -4f);

            // smoke
            for (int i = 0; i < 40; i++)
            {
                float direction = Main.rand.NextBool() ? -1f : 1f;

                Vector2 velocity = new Vector2(
                    Main.rand.NextFloat(4f, 12f) * direction,
                    Main.rand.NextFloat(-0.8f, 0.8f)
                );

                Dust dust = Dust.NewDustPerfect(origin, DustID.Smoke, velocity);

                dust.noGravity = true;
                dust.scale = Main.rand.NextFloat(1f, 1.8f);
            }

            // flame
            for (int i = 0; i < 40; i++)
            {
                float direction = Main.rand.NextBool() ? -1f : 1f;

                Vector2 velocity = new Vector2(
                    Main.rand.NextFloat(10f, 18f) * direction,
                    Main.rand.NextFloat(-1f, 1f)
                );

                Dust dust = Dust.NewDustPerfect(origin, DustID.Torch, velocity);

                dust.noGravity = true;
                dust.scale = Main.rand.NextFloat(1f, 1.8f);
            }
        }
    }
}
