using System;
using System.Collections;
using System.Collections.Generic;
using Chess.AI;
using Chess.Core;
using Chess.Data;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Chess.Presentation
{
    public class GameController : MonoBehaviour
    {
        [SerializeField] private BoardView boardView;
        [SerializeField] private Side aiSide = Side.Black;
        [SerializeField] private float aiDelay = 0.6f;
        [SerializeField, Range(1, 4)] private int aiDepth = 3;
        [SerializeField] private PieceDefinitionAsset testPiece;
        [SerializeField] private Side testPieceSide = Side.White;

        public event Action<bool> BattleEnded;

        private GameState _game;

        private Coord? _selected;

        private List<Move> _selectedMoves = new List<Move>();

        private bool _aiThinking;

        public void StartBattle(Board board)
        {
            //Board board = Board.CreateStandard();

            if (testPiece != null)
            {
                //board.Set(Coord.Parse("b1"), new Piece(testPiece.ToDefinition(), Side.White));
                
                // b1 pour les blancs, b8 pour les noirs : à la place d'un cavalier.
                Coord square = testPieceSide == Side.White ? Coord.Parse("b1") : Coord.Parse("b8");
                board.Set(square, new Piece(testPiece.ToDefinition(), testPieceSide));
            }
            StopAllCoroutines();
            _aiThinking = false;

            _game = new GameState(board);
            Deselect();
            boardView.Refresh(_game.Board);
        }

        private void Update()
        {
            if (_game ==null || _game.IsOver)
                return;

            if (_game.SideToMove == aiSide)
            {
                if (!_aiThinking)
                    StartCoroutine(AITurn());
                // PlayAIMove();
                return;
            }

            if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame)
                return;

            Coord clicked = boardView.ScreenToCoord();
            if (!_game.Board.Contains(clicked))
            {
                Deselect();
                return;
            }

            if (_selected.HasValue)
            {
                Move move = new Move(_selected.Value, clicked);
                if (_selectedMoves.Contains(move))
                {
                    PlayMove(move);
                    return;
                }
            }

            Piece piece = _game.Board.Get(clicked);
            if (piece != null && piece.Side == _game.SideToMove)
                Select(clicked);
            else
                Deselect();
        }

        private IEnumerator AITurn()
        {
            _aiThinking = true;

            yield return new WaitForSeconds(aiDelay);

            PlayAIMove();
            _aiThinking = false;
        }

        private void PlayAIMove()
        {
            //Move? move = GreedyAI.ChooseMove(_game.Board, aiSide);
            Move? move = MinimaxAI.ChooseMove(_game.Board, aiSide,aiDepth);

            if (move.HasValue)
                PlayMove(move.Value);
            else
                Debug.LogWarning($"L'IA ({aiSide}) n'a aucun coup possible.");
        }

        private void Select(Coord coord)
        {
            _selected = coord;
            _selectedMoves = MoveGenerator.GetMoves(_game.Board, coord);
            boardView.ShowHighlights(_selectedMoves);
        }

        private void Deselect()
        {
            _selected = null;
            _selectedMoves.Clear();
            boardView.ClearHighlights();
        }

        private void PlayMove(Move move)
        {
            _game.Play(move);
            Deselect();
            boardView.Refresh(_game.Board);

            if (_game.IsOver)
            {
                bool playerWon = _game.Winner == aiSide.Opponent();
                Debug.Log($"Partie terminée : victoire des {_game.Winner}");
                Debug.Log(playerWon ? "Combat gagné !" : "Combat perdu.");
                BattleEnded?.Invoke(playerWon);
            }
        }
        /// <summary>Arrête le combat : plus de clics, plus d'IA. Le plateau reste affiché.</summary>
        public void StopBattle()
        {
            StopAllCoroutines();
            _aiThinking = false;
            _game = null;      // Update s'arrête dès sa première ligne
            Deselect();
        }
        // private Coord ScreenToCoord()
        // {
        //     Vector2 screen = Mouse.current.position.ReadValue();
        //
        //     Vector3 world = Camera.main.ScreenToWorldPoint(new Vector3(screen.x, screen.y, 0f));
        //
        //     return new Coord(Mathf.RoundToInt(world.x), Mathf.RoundToInt(world.y));
        // }
    }
}