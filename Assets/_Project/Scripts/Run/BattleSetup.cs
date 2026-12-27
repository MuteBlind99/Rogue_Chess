using Chess.Core;

namespace Chess.Run
{
    public static class BattleSetup
    {
        public static Board CreateBoard(Army white, Army black, int size = Board.DefaultSize)
        {
            var board = new Board(size);

            foreach (var (square, definition) in white.Placements)
                board.Set(square, new Piece(definition, Side.White));
            
            foreach (var (square, definition) in black.Placements)
                board.Set(Mirror(square, size), new Piece(definition, Side.Black));
            
            return board;
        }

        public static Coord Mirror(Coord square, int size)
        {
            return new Coord(square.File, size - 1 - square.Rank);
        }
    }
}