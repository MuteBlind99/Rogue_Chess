using UnityEngine;
using Chess.Core;
using System.Collections.Generic;

namespace Chess.Run
{
    public class Army
    {
        private readonly List<(Coord Square, PieceDefinition Definition)> placements =
            new List<(Coord Square, PieceDefinition Definition)>();

        public IReadOnlyList<(Coord Square, PieceDefinition Definition)> Placements => placements;

        public void Place(Coord square, PieceDefinition definition)
        {
            for (int i = 0; i < placements.Count; i++)
            {
                if (placements[i].Square == square)
                {
                    placements[i] = (square, definition);
                    return;
                }
            }
            placements.Add((square, definition));
        }

        public PieceDefinition At(Coord square)
        {
            foreach (var placement in placements)
            {
                if (placement.Square == square)
                    return placement.Definition;
            }

            return null;
        }

        public static Army CreateStandard()
        {
            var army = new Army();

            PieceDefinition[] backRank =
            {
                StandardPieces.Rook, StandardPieces.Knight, StandardPieces.Bishop, StandardPieces.Queen,
                StandardPieces.King, StandardPieces.Bishop, StandardPieces.Knight, StandardPieces.Rook
            };
            for (int file = 0; file < 8; file++)
            {
                army.Place(new Coord(file,0), backRank[file]);
                army.Place(new Coord(file,1), StandardPieces.Pawn);
            }
            return army;
        }
    }
}