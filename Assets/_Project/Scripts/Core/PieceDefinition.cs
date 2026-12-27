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
        public Ability[] Abilities { get; }

        public PieceDefinition(string name, PieceType type, int value, Coord[] jumps, Coord[] slides,
            Ability[] abilities = null)
        {
            Name = name;
            Type = type;
            Value = value;

            Jumps = jumps ?? Array.Empty<Coord>();
            Slides = slides ?? Array.Empty<Coord>();
            Abilities = abilities ?? Array.Empty<Ability>();
        }
        public bool Has<T>() where T : Ability
        {
            foreach (Ability ability in Abilities)
            {
                // "is" vérifie si l'objet est de ce type.
                if (ability is T)
                    return true;
            }

            return false;
        }
    }
}