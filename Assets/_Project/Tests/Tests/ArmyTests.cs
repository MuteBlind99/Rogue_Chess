using Chess.Core;
using Chess.Run;
using NUnit.Framework;

namespace Chess.Core.Tests
{
    public class ArmyTests
    {
        private static readonly PieceDefinition Archbishop = new PieceDefinition(
            "Archevêque", PieceType.Custom, 7,
            StandardPieces.KnightJumps, StandardPieces.BishopDirections);

        [Test]
        public void StandardArmy_Has16Pieces()
        {
            Assert.AreEqual(16, Army.CreateStandard().Placements.Count);
        }

        [Test]
        public void TwoStandardArmies_GiveStandardBoard()
        {
            Board fromArmies = BattleSetup.CreateBoard(Army.CreateStandard(), Army.CreateStandard());
            Board standard = Board.CreateStandard();

            for (int file = 0; file < 8; file++)
            {
                for (int rank = 0; rank < 8; rank++)
                {
                    Coord c = new Coord(file, rank);
                    Piece expected = standard.Get(c);
                    Piece actual = fromArmies.Get(c);

                    if (expected == null)
                    {
                        Assert.IsNull(actual, $"{c} devrait être vide");
                    }
                    else
                    {
                        Assert.IsNotNull(actual, $"{c} devrait contenir {expected}");
                        Assert.AreEqual(expected.Type, actual.Type, $"mauvais type en {c}");
                        Assert.AreEqual(expected.Side, actual.Side, $"mauvais camp en {c}");
                    }
                }
            }
        }

        [Test]
        public void CustomPiece_IsPlacedForItsSideOnly()
        {
            Army white = Army.CreateStandard();
            white.Place(Coord.Parse("b1"), Archbishop);

            Board board = BattleSetup.CreateBoard(white, Army.CreateStandard());

            Assert.AreSame(Archbishop, board.Get(Coord.Parse("b1")).Definition);
            Assert.AreEqual(Side.White, board.Get(Coord.Parse("b1")).Side);
            Assert.AreEqual(PieceType.Knight, board.Get(Coord.Parse("b8")).Type);   // les noirs n'ont pas changé
        }

        [Test]
        public void BlackArmy_IsMirrored()
        {
            var black = new Army();
            black.Place(Coord.Parse("a1"), StandardPieces.Rook);

            Board board = BattleSetup.CreateBoard(new Army(), black);

            Piece rook = board.Get(Coord.Parse("a8"));
            Assert.IsNotNull(rook);
            Assert.AreEqual(Side.Black, rook.Side);
            Assert.IsNull(board.Get(Coord.Parse("a1")));
        }

        [Test]
        public void Place_ReplacesExistingPiece()
        {
            Army army = Army.CreateStandard();

            army.Place(Coord.Parse("c1"), Archbishop);

            Assert.AreSame(Archbishop, army.At(Coord.Parse("c1")));
            Assert.AreEqual(16, army.Placements.Count);   // remplacé, pas ajouté
        }
    }
}