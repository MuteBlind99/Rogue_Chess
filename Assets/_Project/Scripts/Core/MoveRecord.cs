using System;
using System.Collections.Generic;
using Chess.Core;

namespace Chess.Core
{
    public readonly struct MoveRecord
    {
        public readonly  Move Move;
        public readonly Piece Moved;
        public readonly Piece Captured;
        public readonly bool BrokeShield;

        public MoveRecord(Move move, Piece moved, Piece captured, bool brokeShield = false)
        {
            Move = move;
            Moved = moved;
            Captured = captured;
            BrokeShield = brokeShield;
        }
        
    }
}