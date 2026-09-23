using System.Collections.Generic;
using OddModName.Common.Interfaces;
using Terraria;
using Terraria.ModLoader;

namespace OddModName.Common.Players
{
    public class ConcoctionMechanismPlayer : ModPlayer
    {
        private readonly Dictionary<int, int> timers = new();
        private readonly Dictionary<int, int> activeTimers = new();

        public bool Every(int buffType, int interval)
        {
            if (!timers.ContainsKey(buffType))
                timers[buffType] = 0;

            timers[buffType]++;

            if (timers[buffType] >= interval)
            {
                timers[buffType] = 0;
                return true;
            }

            return false;
        }

        public override void PostUpdateBuffs()
        {
            List<int> expiredTimers = new();

            foreach (int buffType in timers.Keys)
            {
                if (!Player.HasBuff(buffType))
                {
                    expiredTimers.Add(buffType);
                }
            }

            foreach (int buffType in expiredTimers)
                timers.Remove(buffType);

            List<int> expiredActiveTimers = new();

            foreach (int buffType in activeTimers.Keys)
            {
                if (!Player.HasBuff(buffType))
                {
                    expiredActiveTimers.Add(buffType);
                    continue;
                }

                activeTimers[buffType]--;

                if (activeTimers[buffType] <= 0)
                    expiredActiveTimers.Add(buffType);
            }

            foreach (int buffType in expiredActiveTimers)
            {
                activeTimers.Remove(buffType);
                Player.ClearBuff(buffType);
            }
        }

        public void ResetTimer(int buffType)
        {
            timers.Remove(buffType);
        }

        public bool TimerReady(int buffType)
        {
            return !timers.TryGetValue(buffType, out int timer) || timer == 0;
        }

        public bool StartActiveTimer(int buffType, int duration)
        {
            if (activeTimers.ContainsKey(buffType))
                return false;

            activeTimers[buffType] = duration;
            return true;
        }

        public bool IsActive(int buffType)
        {
            return activeTimers.ContainsKey(buffType);
        }

        public override void OnHitByNPC(NPC npc, Player.HurtInfo hurtInfo)
        {
            base.OnHitByNPC(npc, hurtInfo);

            TriggerHurtReactions(hurtInfo);
        }

        private void TriggerHurtReactions(Player.HurtInfo hurtInfo)
        {
            for (int i = 0; i < Player.buffType.Length; i++)
            {
                int buffType = Player.buffType[i];

                if (buffType <= 0)
                    continue;

                ModBuff buff = BuffLoader.GetBuff(buffType);

                if (buff is IPlayerHurtReaction reaction)
                {
                    reaction.OnPlayerHurt(Player, hurtInfo);
                }
            }
        }
    }
}
