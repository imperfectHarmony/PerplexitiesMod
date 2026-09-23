using Terraria;

namespace OddModName.Common.Interfaces
{
    public interface IPlayerHurtReaction
    {
        void OnPlayerHurt(Player player, Player.HurtInfo hurtInfo);
    }
}
