using System.Collections.Generic;

namespace Chess.Core
{
    public class StandardPieces
    {
        public static readonly Coord[] KnightJumps =
        {
            new Coord(1, 2), new Coord(2, 1), new Coord(2, -1), new Coord(1, -2),
            new Coord(-1, -2), new Coord(-2, -1), new Coord(-2, 1), new Coord(-1, 2)
        };

        public static readonly Coord[] KingJumps =
        {
            new Coord(0, 1), new Coord(1, 1), new Coord(1, 0), new Coord(1, -1),
            new Coord(0, -1), new Coord(-1, -1), new Coord(-1, 0), new Coord(-1, 1)
        };

        public static readonly Coord[] RookDirections =
        {
            new Coord(0, 1), new Coord(0, -1), new Coord(1, 0), new Coord(-1, 0)
        };

        public static readonly Coord[] BishopDirections =
        {
            new Coord(1, 1), new Coord(1, -1), new Coord(-1, 1), new Coord(-1, -1)
        };

        public static readonly PieceDefinition Pawn =
            new PieceDefinition("Pion", PieceType.Pawn, 1, null, null); // déplacements codés à part

        public static readonly PieceDefinition Knight =
            new PieceDefinition("Cavalier", PieceType.Knight, 3, KnightJumps, null);

        public static readonly PieceDefinition Bishop =
            new PieceDefinition("Fou", PieceType.Bishop, 3, null, BishopDirections);

        public static readonly PieceDefinition Rook =
            new PieceDefinition("Tour", PieceType.Rook, 5, null, RookDirections);

        public static readonly PieceDefinition Queen =
            new PieceDefinition("Dame", PieceType.Queen, 9, null, Combine(RookDirections, BishopDirections));

        public static readonly PieceDefinition King =
            new PieceDefinition("Roi", PieceType.King, 1000, KingJumps, null);

        /// <summary>La définition classique d'un type de pièce.</summary>
        public static PieceDefinition For(PieceType type)
        {
            return type switch
            {
                PieceType.Pawn => Pawn,
                PieceType.Knight => Knight,
                PieceType.Bishop => Bishop,
                PieceType.Rook => Rook,
                PieceType.Queen => Queen,
                PieceType.King => King,
                _ => throw new System.ArgumentOutOfRangeException(nameof(type))
            };
        }

        /// <summary>Met deux tableaux bout à bout : la dame = tour + fou, sans recopier les directions.</summary>
        public static Coord[] Combine(Coord[] a, Coord[] b)
        {
            var result = new List<Coord>(a);
            result.AddRange(b);
            return result.ToArray();
        }
    }
}