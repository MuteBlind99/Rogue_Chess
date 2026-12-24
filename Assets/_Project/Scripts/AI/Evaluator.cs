using Chess.Core;

namespace Chess.AI
{
    public static class Evaluator
    {
        public static int KingValue => StandardPieces.King.Value;

        public static int Evaluate(Board board)
        {
            int score = 0;
            foreach (var (_, piece) in board.AllPieces())
            {
                int value = piece.Definition.Value;

                if (piece.Side == Side.White)
                    score += value;
                else
                    score -= value;
            }

            return score;
        }
    }
}