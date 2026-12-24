using System;

namespace Chess.Core
{
    public class PieceDefinition
    {
        public string Name { get; }
        public PieceType Type { get; }
        public int Value { get; }
        public Coord[] Jumps { get; }
        public Coord[] Slides { get; }

        public PieceDefinition(string name, PieceType type, int value, Coord[] jumps, Coord[] slides)
        {
            Name = name;
            Type = type;
            Value = value;
            
            Jumps = jumps ?? Array.Empty<Coord>();
            Slides = slides ?? Array.Empty<Coord>();
        }
    }
}