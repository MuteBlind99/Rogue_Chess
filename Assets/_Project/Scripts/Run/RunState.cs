using System;
using System.Collections.Generic;
using Chess.Core;

namespace Chess.Run
{
    /// <summary>Les états possibles d'une run. Elle est toujours dans exactement un de ces états.</summary>
    public enum RunStatus
    {
        InCombat,         // un combat est en cours
        ChoosingReward,   // victoire : le joueur choisit sa récompense
        Won,              // tous les combats sont gagnés
        Lost              // un combat est perdu
    }

    /// <summary>
    /// Le déroulement d'une run : l'armée du joueur, le combat en cours, les récompenses.
    /// Comme GameState pour une partie, elle fait respecter les règles et refuse les actions interdites.
    /// </summary>
    public class RunState
    {
        public const int OptionsPerReward = 2;

        private readonly List<PieceDefinition> rewardPool;
        private readonly System.Random random;
        private readonly List<PieceDefinition> rewardOptions = new List<PieceDefinition>();

        public Army PlayerArmy { get; }
        public int CombatIndex { get; private set; }
        public int TotalCombats { get; }
        public RunStatus Status { get; private set; }
        public IReadOnlyList<PieceDefinition> RewardOptions => rewardOptions;

        public RunState(Army army, IReadOnlyList<PieceDefinition> rewardPool, int seed, int totalCombats = 3)
        {
            PlayerArmy = army ?? throw new ArgumentNullException(nameof(army));

            // Une copie : si l'appelant modifie sa liste plus tard, la run n'est pas affectée.
            this.rewardPool = new List<PieceDefinition>(rewardPool);

            // Même graine → même suite de tirages. System.Random en entier : pas UnityEngine.Random.
            random = new System.Random(seed);

            TotalCombats = totalCombats;
            CombatIndex = 0;
            Status = RunStatus.InCombat;
        }

        /// <summary>L'armée de l'IA pour le combat en cours. Pour l'instant, toujours l'armée standard.</summary>
        public Army CreateEnemyArmy()
        {
            return Army.CreateStandard();
        }

        /// <summary>À appeler à la fin de chaque combat.</summary>
        public void ReportCombatResult(bool playerWon)
        {
            if (Status != RunStatus.InCombat)
                throw new InvalidOperationException($"Aucun combat en cours (état : {Status}).");

            if (!playerWon)
            {
                Status = RunStatus.Lost;
                return;
            }

            // Victoire au dernier combat : la run est gagnée, pas de récompense.
            if (CombatIndex == TotalCombats - 1)
            {
                Status = RunStatus.Won;
                return;
            }

            DrawRewardOptions();
            Status = RunStatus.ChoosingReward;
        }

        /// <summary>Remplace la pièce de l'armée sur "square" par l'option choisie.</summary>
        public void ChooseReward(int optionIndex, Coord square)
        {
            if (Status != RunStatus.ChoosingReward)
                throw new InvalidOperationException($"Aucune récompense à choisir (état : {Status}).");

            if (optionIndex < 0 || optionIndex >= rewardOptions.Count)
                throw new ArgumentOutOfRangeException(nameof(optionIndex));

            PieceDefinition current = PlayerArmy.At(square);
            if (current == null)
                throw new ArgumentException($"Aucune pièce de l'armée en {square}.", nameof(square));

            if (current.Type == PieceType.King)
                throw new ArgumentException("Le roi ne peut pas être remplacé.", nameof(square));

            PlayerArmy.Place(square, rewardOptions[optionIndex]);

            // Passage au combat suivant.
            rewardOptions.Clear();
            CombatIndex++;
            Status = RunStatus.InCombat;
        }

        /// <summary>Tire des pièces DIFFÉRENTES dans le pool.</summary>
        private void DrawRewardOptions()
        {
            rewardOptions.Clear();
            var candidates = new List<PieceDefinition>(rewardPool);

            while (rewardOptions.Count < OptionsPerReward && candidates.Count > 0)
            {
                int index = random.Next(candidates.Count);   // entre 0 et Count - 1
                rewardOptions.Add(candidates[index]);
                candidates.RemoveAt(index);                  // retirée : elle ne peut pas sortir deux fois
            }
        }
    }
}