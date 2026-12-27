using Chess.Core;
using Chess.AI;
using System.Collections.Generic;
using NUnit.Framework;

namespace Chess.Core.Tests
{
    public class AbilityTests
    {
        // Une tour avec la compétence Fantôme, définie ici pour le test.
        private static readonly PieceDefinition GhostRook = new PieceDefinition(
            "Tour fantôme", PieceType.Custom, 6,
            null,
            StandardPieces.RookDirections,
            new Ability[] { new GhostAbility() });

        // Une tour blindée, pour les tests.
        private static readonly PieceDefinition ArmoredRook = new PieceDefinition(
            "Tour blindée", PieceType.Custom, 7,
            null,
            StandardPieces.RookDirections,
            new Ability[] { new ArmoredAbility() });

        // Tour blanche en a1, tour noire blindée en a8.
        private static Board CreateArmoredPosition(out Piece whiteRook, out Piece armored)
        {
            var board = new Board();
            whiteRook = new Piece(PieceType.Rook, Side.White);
            armored = new Piece(ArmoredRook, Side.Black);
            board.Set(Coord.Parse("a1"), whiteRook);
            board.Set(Coord.Parse("a8"), armored);
            return board;
        }

        [Test]
        public void NormalRook_IsBlockedByAlly()
        {
            var board = new Board();
            board.Set(Coord.Parse("a1"), new Piece(PieceType.Rook, Side.White));
            board.Set(Coord.Parse("a2"), new Piece(PieceType.Pawn, Side.White));

            var moves = MoveGenerator.GetMoves(board, Coord.Parse("a1"));

            Assert.AreEqual(7, moves.Count); // seulement la rangée b1 à h1
        }

        [Test]
        public void GhostRook_PassesThroughAlly()
        {
            var board = new Board();
            board.Set(Coord.Parse("a1"), new Piece(GhostRook, Side.White));
            board.Set(Coord.Parse("a2"), new Piece(PieceType.Pawn, Side.White));

            var moves = MoveGenerator.GetMoves(board, Coord.Parse("a1"));

            Assert.AreEqual(13, moves.Count); // 6 sur la colonne + 7 sur la rangée
            Assert.Contains(Move.Parse("a1-a8"), moves); // elle traverse jusqu'au bout
            CollectionAssert.DoesNotContain(moves, Move.Parse("a1-a2")); // mais ne se pose pas sur l'allié
        }

        [Test]
        public void GhostRook_StillStopsAfterCapture()
        {
            var board = new Board();
            board.Set(Coord.Parse("a1"), new Piece(GhostRook, Side.White));
            board.Set(Coord.Parse("a2"), new Piece(PieceType.Pawn, Side.White));
            board.Set(Coord.Parse("a5"), new Piece(PieceType.Pawn, Side.Black));

            var moves = MoveGenerator.GetMoves(board, Coord.Parse("a1"));

            Assert.AreEqual(10, moves.Count); // a3, a4, a5 + 7 sur la rangée
            Assert.Contains(Move.Parse("a1-a5"), moves);
            CollectionAssert.DoesNotContain(moves, Move.Parse("a1-a6"));
        }

        [Test]
        public void Has_DetectsAbility()
        {
            Assert.IsTrue(GhostRook.Has<GhostAbility>());
            Assert.IsFalse(StandardPieces.Rook.Has<GhostAbility>());
        }

        [Test]
        public void ArmoredPiece_StartsWithShield()
        {
            Assert.IsTrue(new Piece(ArmoredRook, Side.Black).HasShield);
            Assert.IsFalse(new Piece(PieceType.Rook, Side.Black).HasShield);
        }

        [Test]
        public void FirstCapture_BreaksShield_NobodyMoves()
        {
            Board board = CreateArmoredPosition(out Piece whiteRook, out Piece armored);

            MoveRecord record = board.MakeMove(Move.Parse("a1-a8"));

            Assert.AreSame(whiteRook, board.Get(Coord.Parse("a1"))); // l'attaquant n'a pas bougé
            Assert.AreSame(armored, board.Get(Coord.Parse("a8"))); // la pièce blindée est toujours là
            Assert.IsFalse(armored.HasShield); // mais son bouclier est brisé
            Assert.IsNull(record.Captured);
            Assert.IsTrue(record.BrokeShield);
        }

        [Test]
        public void SecondCapture_CapturesNormally()
        {
            Board board = CreateArmoredPosition(out Piece whiteRook, out Piece armored);

            board.MakeMove(Move.Parse("a1-a8")); // brise le bouclier
            MoveRecord record = board.MakeMove(Move.Parse("a1-a8")); // capture pour de bon

            Assert.AreSame(armored, record.Captured);
            Assert.AreSame(whiteRook, board.Get(Coord.Parse("a8")));
        }

        [Test]
        public void UndoShieldBreak_RestoresShield()
        {
            Board board = CreateArmoredPosition(out Piece whiteRook, out Piece armored);

            MoveRecord record = board.MakeMove(Move.Parse("a1-a8"));
            board.UndoMove(record);

            Assert.IsTrue(armored.HasShield);
            Assert.AreSame(whiteRook, board.Get(Coord.Parse("a1")));
            Assert.AreSame(armored, board.Get(Coord.Parse("a8")));
        }

        [Test]
        public void ShieldBreak_ConsumesTurn()
        {
            Board board = CreateArmoredPosition(out _, out _); // "_" : on n'a pas besoin des pièces ici
            var game = new GameState(board);

            game.Play(Move.Parse("a1-a8"));

            Assert.AreEqual(Side.Black, game.SideToMove);
            Assert.IsFalse(game.IsOver);
        }

        [Test]
        public void AISearch_LeavesShieldIntact()
        {
            Board board = CreateArmoredPosition(out _, out Piece armored);
            var before = new List<(Coord, Piece)>(board.AllPieces());

            MinimaxAI.ChooseMove(board, Side.White, 3);

            var after = new List<(Coord, Piece)>(board.AllPieces());
            CollectionAssert.AreEqual(before, after);
            Assert.IsTrue(armored.HasShield); // la liste ne compare pas les boucliers : on vérifie à part
        }
    }
}