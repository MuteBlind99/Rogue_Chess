using Chess.AI;
using Chess.Core;
using NUnit.Framework;

namespace Chess.Core.Tests
{
    /// <summary>
    /// Des pièces que le Core ne connaît pas : elles sont définies ICI, dans les tests.
    /// Si elles jouent correctement, c'est que le Core sait faire jouer n'importe quelle pièce
    /// décrite par des données.
    /// </summary>
    public class FairyPiecesTests
    {
        // L'archevêque : les sauts du cavalier + les glissements du fou.
        private static readonly PieceDefinition Archbishop = new PieceDefinition(
            "Archevêque", PieceType.Custom, 7,
            StandardPieces.KnightJumps,
            StandardPieces.BishopDirections);

        // Le chameau : un saut allongé, 3 cases dans un sens et 1 dans l'autre.
        private static readonly PieceDefinition Camel = new PieceDefinition(
            "Chameau", PieceType.Custom, 3,
            new[]
            {
                new Coord(1, 3), new Coord(3, 1), new Coord(3, -1), new Coord(1, -3),
                new Coord(-1, -3), new Coord(-3, -1), new Coord(-3, 1), new Coord(-1, 3)
            },
            null);

        [Test]
        public void Archbishop_OnD4_Has21Moves()
        {
            var board = new Board();
            board.Set(Coord.Parse("d4"), new Piece(Archbishop, Side.White));

            var moves = MoveGenerator.GetMoves(board, Coord.Parse("d4"));

            Assert.AreEqual(21, moves.Count);
            Assert.Contains(Move.Parse("d4-a1"), moves);   // glissement de fou
            Assert.Contains(Move.Parse("d4-e6"), moves);   // saut de cavalier
        }

        [Test]
        public void Archbishop_JumpsOverBlockedDiagonal()
        {
            var board = new Board();
            board.Set(Coord.Parse("a1"), new Piece(Archbishop, Side.White));
            board.Set(Coord.Parse("b2"), new Piece(PieceType.Pawn, Side.White));   // bloque la diagonale

            var moves = MoveGenerator.GetMoves(board, Coord.Parse("a1"));

            Assert.AreEqual(2, moves.Count);
            Assert.Contains(Move.Parse("a1-b3"), moves);
            Assert.Contains(Move.Parse("a1-c2"), moves);
        }

        [Test]
        public void Camel_OnD4_Has8Moves()
        {
            var board = new Board();
            board.Set(Coord.Parse("d4"), new Piece(Camel, Side.White));

            var moves = MoveGenerator.GetMoves(board, Coord.Parse("d4"));

            Assert.AreEqual(8, moves.Count);
            Assert.Contains(Move.Parse("d4-e7"), moves);
            Assert.Contains(Move.Parse("d4-a3"), moves);
        }

        [Test]
        public void Camel_OnA1_Has2Moves()
        {
            var board = new Board();
            board.Set(Coord.Parse("a1"), new Piece(Camel, Side.White));

            var moves = MoveGenerator.GetMoves(board, Coord.Parse("a1"));

            Assert.AreEqual(2, moves.Count);
            Assert.Contains(Move.Parse("a1-b4"), moves);
            Assert.Contains(Move.Parse("a1-d2"), moves);
        }

        [Test]
        public void Archbishop_IsWorth7()
        {
            var board = new Board();
            board.Set(Coord.Parse("d4"), new Piece(Archbishop, Side.White));

            Assert.AreEqual(7, Evaluator.Evaluate(board));
        }
    }
}