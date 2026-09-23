using System.Collections.Generic;
using OddModName.Common.Players;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace OddModName.Content.Buffs.UnstableConcoctions
{
    public class NeuralApathyDebuff : ModBuff
    {
        public override string Texture =>
            "OddModName/Content/Buffs/UnstableConcoctions/Negatives/NeuralApathy/NeuralApathyDebuff";

        private const int ReconfigureInterval = 60 * 10;

        private static readonly DamageClass[] TargetDamageClasses =
        [
            DamageClass.Ranged,
            DamageClass.Melee,
            DamageClass.Magic,
            DamageClass.Summon,
        ];

        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            ConcoctionMechanismPlayer timerPlayer =
                player.GetModPlayer<ConcoctionMechanismPlayer>();

            NeuralApathyPlayer modPlayer = player.GetModPlayer<NeuralApathyPlayer>();

            if (
                modPlayer.NerfedDamageClasses.Count == 0
                || timerPlayer.Every(Type, ReconfigureInterval)
            )
            {
                SelectNewDamageClass(modPlayer);
            }

            foreach (DamageClass damageClass in modPlayer.NerfedDamageClasses)
            {
                player.GetDamage(damageClass) -= 0.5f;
            }
        }

        private static void SelectNewDamageClass(NeuralApathyPlayer modPlayer)
        {
            modPlayer.NerfedDamageClasses.Clear();

            DamageClass selected = TargetDamageClasses[Main.rand.Next(TargetDamageClasses.Length)];

            modPlayer.NerfedDamageClasses.Add(selected);

            if (selected == DamageClass.Melee)
                modPlayer.NerfedDamageClasses.Add(DamageClass.MeleeNoSpeed);

            if (selected == DamageClass.Summon)
                modPlayer.NerfedDamageClasses.Add(DamageClass.SummonMeleeSpeed);
        }

        public override void ModifyBuffText(ref string buffName, ref string tip, ref int rare)
        {
            Player player = Main.LocalPlayer;

            NeuralApathyPlayer modPlayer = player.GetModPlayer<NeuralApathyPlayer>();

            if (modPlayer.NerfedDamageClasses.Count == 0)
                return;

            DamageClass selected = modPlayer.NerfedDamageClasses[0];

            string className = "Unknown";

            if (selected == DamageClass.Ranged)
                className = "Ranged";
            else if (selected == DamageClass.Melee)
                className = "Melee";
            else if (selected == DamageClass.Magic)
                className = "Magic";
            else if (selected == DamageClass.Summon)
                className = "Summon";

            tip += $"\nCurrently suppressing: {className}";
        }
    }

    public class NeuralApathyPlayer : ModPlayer
    {
        public List<DamageClass> NerfedDamageClasses = new();
    }
}
