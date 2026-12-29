using System.Collections.Generic;
using Chess.Core;
using Chess.Data;
using Chess.Run;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Chess.Presentation
{
    /// <summary>
    /// Gère la run : crée les combats, reçoit leur résultat, distribue les récompenses.
    /// Les règles de la run sont dans RunState (Core) ; ce script ne fait que les relier à Unity.
    /// </summary>
    public class RunController : MonoBehaviour
    {
        [SerializeField] private GameController gameController;
        [SerializeField] private PieceDefinitionAsset[] rewardPool = new PieceDefinitionAsset[0];

        [Tooltip("0 = une graine au hasard. Une autre valeur rejoue toujours la même run.")]
        [SerializeField] private int seed;

        private RunState _run;

        private void Start()
        {
            // Les assets de l'inspecteur deviennent des définitions pour le Core.
            var pool = new List<PieceDefinition>();
            foreach (PieceDefinitionAsset asset in rewardPool)
            {
                if (asset != null)
                    pool.Add(asset.ToDefinition());
            }

            // UnityEngine.Random en entier : System.Random existe aussi, il faut préciser lequel.
            int runSeed = seed != 0 ? seed : UnityEngine.Random.Range(1, int.MaxValue);
            Debug.Log($"Nouvelle run (graine {runSeed})");

            _run = new RunState(Army.CreateStandard(), pool, runSeed);

            // On s'abonne à la fin des combats.
            gameController.BattleEnded += OnBattleEnded;

            StartCombat();
        }

        private void OnDestroy()
        {
            // On se désabonne, pour ne jamais être appelé après avoir été détruit.
            if (gameController != null)
                gameController.BattleEnded -= OnBattleEnded;
        }

        private void StartCombat()
        {
            Debug.Log($"Combat {_run.CombatIndex + 1} / {_run.TotalCombats}");

            Board board = BattleSetup.CreateBoard(_run.PlayerArmy, _run.CreateEnemyArmy());
            gameController.StartBattle(board);
        }

        // Appelée par l'événement BattleEnded du GameController.
        private void OnBattleEnded(bool playerWon)
        {
            _run.ReportCombatResult(playerWon);

            switch (_run.Status)
            {
                case RunStatus.ChoosingReward:
                    ChooseRewardAutomatically();
                    break;

                case RunStatus.Won:
                    Debug.Log("Run gagnée !");
                    break;

                case RunStatus.Lost:
                    Debug.Log($"Run perdue au combat {_run.CombatIndex + 1}.");
                    break;
            }
        }

        // TEMPORAIRE (étape 3a) : sera remplacé par l'écran de récompense à l'étape 3b.
        private void ChooseRewardAutomatically()
        {
            if (_run.RewardOptions.Count == 0)
            {
                Debug.LogError("Aucune récompense possible : le Reward Pool est vide.");
                return;
            }

            for (int i = 0; i < _run.RewardOptions.Count; i++)
                Debug.Log($"Option {i} : {_run.RewardOptions[i].Name}");

            Debug.Log($"Choix automatique : {_run.RewardOptions[0].Name} en b1");
            _run.ChooseReward(0, Coord.Parse("b1"));

            StartCombat();
        }

#if UNITY_EDITOR
        // Triche, seulement dans l'éditeur : W = gagner le combat en cours.
        private void Update()
        {
            if (Keyboard.current != null
                && Keyboard.current.wKey.wasPressedThisFrame
                && _run != null
                && _run.Status == RunStatus.InCombat)
            {
                Debug.Log("[Triche] Victoire forcée");
                OnBattleEnded(true);
            }
        }
#endif
    }
}