using System;

namespace Chess.Core
{
    /// <summary>
    /// Une pièce posée sur le plateau. C'est une classe (et non une struct) parce qu'elle
    /// portera plus tard un état qui change : compétences, charges, bouclier...
    /// </summary>
    public class Piece
    {
        public PieceDefinition Definition {get; }
        public Side Side { get; }
        /// <summary>Utile pour le premier double pas du pion.</summary>
        public bool HasMoved { get; set; }

        public bool HasShield { get; set; }
        
        public PieceType Type=> Definition.Type;
        

        public Piece(PieceDefinition definition, Side side)
        {
            if (definition == null)
                throw new ArgumentNullException(nameof(definition));
            
            Definition = definition;
            Side = side;
            HasShield = definition.Has<ArmoredAbility>();
        }
        public Piece(PieceType type, Side side): this(StandardPieces.For(type), side){ }
        public override string ToString() => $"{Side} {Type}";
    }
}
