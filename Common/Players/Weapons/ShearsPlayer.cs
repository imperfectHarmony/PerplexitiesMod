using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace OddModName.Common.Players
{
    public class ShearsPlayer : ModPlayer
    {
        public int DashCooldown;
        public int DashTime;
        public int MaxDashImmunityFrames;
        public bool DashImmunityTriggered;

        public Vector2 DashDirection;

        public override void PostUpdate()
        {
            if (DashCooldown > 0)
                DashCooldown--;

            if (DashTime > 0)
                DashTime--;

            if (DashTime > 0)
            {
                Player.velocity = DashDirection * 18f;
                Player.armorEffectDrawShadow = true;
            }
        }

        public override void OnHitByNPC(NPC npc, Player.HurtInfo hurtInfo)
        {
            if (DashTime > 0 && DashImmunityTriggered == false)
            {
                Player.AddImmuneTime(hurtInfo.CooldownCounter, MaxDashImmunityFrames);
            }
            DashImmunityTriggered = true;
            hurtInfo.Cancelled = true;
        }
    }
}
