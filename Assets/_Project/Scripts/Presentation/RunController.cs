using System.Collections.Generic;
using Chess.Core;
using Chess.Data;
using Chess.Run;
using Chess.UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Chess.Presentation
{
    /// <summary>
    /// Gère la run : crée les combats, reçoit leur résultat, distribue les récompenses.
    /// Les règles sont dans RunState ; ce script les relie à Unity.
    /// </summary>
    public class RunController : MonoBehaviour
    {
        private const int NoPendingOption = -1;

        [SerializeField] private GameController gameController;
        [SerializeField] private BoardView boardView;
        [SerializeField] private RewardScreen rewardScreen;
        [SerializeField] private PieceDefinitionAsset[] rewardPool = new PieceDefinitionAsset[0];
        [SerializeField] private RunEndScreen runEndScreen;

        private readonly List<PieceDefinition> _pool = new List<PieceDefinition>();

        [Tooltip("0 = une graine au hasard. Une autre valeur rejoue toujours la même run.")] [SerializeField]
        private int seed;


        private RunState _run;

        // L'option choisie, en attente de sa case.
        private int _pendingOption = NoPendingOption;

        private void Start()
        {
            foreach (PieceDefinitionAsset asset in rewardPool)
            {
                if (asset != null)
                    _pool.Add(asset.ToDefinition());
            }

            gameController.BattleEnded += OnBattleEnded;
            rewardScreen.OptionChosen += OnOptionChosen;
            runEndScreen.NewRunRequested += OnNewRunRequested;

            StartRun();
        }

        private void OnDestroy()
        {
            if (gameController != null)
                gameController.BattleEnded -= OnBattleEnded;

            if (rewardScreen != null)
                rewardScreen.OptionChosen -= OnOptionChosen;

            if (runEndScreen != null)
                runEndScreen.NewRunRequested -= OnNewRunRequested;
        }

        private void OnNewRunRequested()
        {
            runEndScreen.Hide();
            StartRun();
        }

// À chaque nouvelle run.
        private void StartRun()
        {
            int runSeed = seed != 0 ? seed : UnityEngine.Random.Range(1, int.MaxValue);
            Debug.Log($"Nouvelle run (graine {runSeed})");

            _pendingOption = NoPendingOption;
            _run = new RunState(Army.CreateStandard(), _pool, runSeed);
            StartCombat();
        }

        private void Update()
        {
#if UNITY_EDITOR
            // Triche, seulement dans l'éditeur : W = gagner le combat en cours.
            if (_run.Status == RunStatus.InCombat
                && Keyboard.current != null
                && Keyboard.current.wKey.wasPressedThisFrame)
            {
                OnBattleEnded(true);
                return;
            }
#endif

            bool isPlacing = _pendingOption != NoPendingOption;
            if (isPlacing && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
                TryPlaceReward();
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
            gameController.StopBattle();
            _run.ReportCombatResult(playerWon);

            switch (_run.Status)
            {
                case RunStatus.ChoosingReward:
                    ShowRewards();
                    break;

                case RunStatus.Won:
                case RunStatus.Lost:
                    bool won = _run.Status == RunStatus.Won;
                    runEndScreen.Show(won, _run.CombatIndex + 1, _run.TotalCombats);
                    break;
            }
        }

        // Étape 1 : le joueur voit les options.
        private void ShowRewards()
        {
            if (_run.RewardOptions.Count == 0)
            {
                Debug.LogError("Aucune récompense possible : le Reward Pool est vide.");
                return;
            }

            rewardScreen.Show(_run.RewardOptions);
        }

        // Étape 2 : il en a choisi une, on lui montre son armée.
        private void OnOptionChosen(int option)
        {
            _pendingOption = option;
            rewardScreen.ShowPlacementHint();

            // Une armée ennemie vide : seules les pièces du joueur s'affichent.
            boardView.Refresh(BattleSetup.CreateBoard(_run.PlayerArmy, new Army()));

            var squares = new List<Coord>();
            foreach (var (square, definition) in _run.PlayerArmy.Placements)
            {
                if (IsReplaceable(definition))
                    squares.Add(square);
            }

            boardView.ShowSquareHighlights(squares);
        }

        // Étape 3 : il clique sur la pièce à remplacer.
        private void TryPlaceReward()
        {
            Coord square = boardView.ScreenToCoord();

            // Case vide, hors du plateau, ou roi : on attend un autre clic.
            if (!IsReplaceable(_run.PlayerArmy.At(square)))
                return;

            _run.ChooseReward(_pendingOption, square);
            _pendingOption = NoPendingOption;

            rewardScreen.Hide();
            boardView.ClearHighlights();
            StartCombat();
        }

        private static bool IsReplaceable(PieceDefinition definition)
        {
            return definition != null && definition.Type != PieceType.King;
        }
    }
}