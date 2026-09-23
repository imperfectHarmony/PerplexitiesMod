using OddModName.Common.GlobalItems;
using OddModName.Content.Infusions;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

// TODO: projectle needs to know what infusion and what weapon made it.

namespace OddModName.Common.GlobalProjectiles
{
    public class InfusionGlobalProjectile : GlobalProjectile
    {
        public override bool InstancePerEntity => true;

        public InfusionID Infusion = InfusionID.None;

        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            if (projectile.owner < 0 || projectile.owner >= Main.maxPlayers)
                return;

            Player player = Main.player[projectile.owner];

            if (player == null)
                return;

            Item item = player.HeldItem;

            if (item == null || item.IsAir)
                return;

            InfusionGlobalItem infusion = item.GetGlobalItem<InfusionGlobalItem>();

            Infusion = infusion.Infusion;
        }

        public override void OnHitNPC(
            Projectile projectile,
            NPC target,
            NPC.HitInfo hit,
            int damageDone
        )
        {
            if (Infusion == InfusionID.None)
                return;

            Player player = Main.player[projectile.owner];

            Item item = player.HeldItem;

            if (item == null || item.IsAir)
                return;

            InfusionGlobalItem infusion = item.GetGlobalItem<InfusionGlobalItem>();

            InfusionLoader
                .GetOrDefault(Infusion)
                .OnHitProjectile(projectile, player, infusion, target, hit, damageDone);
        }
    }

    //public class InfusionGlobalProjectile : GlobalProjectile
    //{
    //    public override bool InstancePerEntity => true;

    //    public bool HasGrit;

    //    public override void OnSpawn(
    //        Projectile projectile,
    //        IEntitySource source)
    //    {
    //        if (projectile.owner < 0 ||
    //            projectile.owner >= Main.maxPlayers)
    //            return;

    //        Player player = Main.player[projectile.owner];

    //        if (player == null)
    //            return;

    //        Item item = player.HeldItem;

    //        if (item == null || item.IsAir)
    //            return;

    //        InfusionGlobalItem infusion =
    //            item.GetGlobalItem<InfusionGlobalItem>();

    //        if (infusion.Infusion == InfusionID.Grit)
    //        {
    //            HasGrit = true;
    //        }
    //    }

    //    public override void OnHitNPC(
    //        Projectile projectile,
    //        NPC target,
    //        NPC.HitInfo hit,
    //        int damageDone)
    //    {
    //        if (!HasGrit)
    //            return;

    //        Player player = Main.player[projectile.owner];

    //        Item item = player.HeldItem;

    //        if (item == null || item.IsAir)
    //            return;

    //        if (target.immortal || target.dontTakeDamage)
    //            return;

    //        InfusionGlobalItem infusion =
    //            item.GetGlobalItem<InfusionGlobalItem>();

    //        infusion.InfusionDamageDealt += damageDone;

    //        Main.NewText(
    //            $"GRIT PROJECTILE HIT: +{damageDone} | Total: {infusion.InfusionDamageDealt:F0}",
    //            Microsoft.Xna.Framework.Color.Orange
    //        );
    //    }
    //}
}
