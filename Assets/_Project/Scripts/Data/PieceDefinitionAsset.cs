using Chess.Core;
using UnityEngine;
using System.Collections.Generic;

namespace Chess.Data
{
    [CreateAssetMenu(fileName = "NewPiece", menuName = "Chess/Piece Definition")]
    public class PieceDefinitionAsset : ScriptableObject
    {
        [SerializeField] private string displayName = "Nouvelle pièce";
        [SerializeField] private int value = 3;
        
        [SerializeField] private AbilityAsset[] abilities = new AbilityAsset[0];
        
        [SerializeField] private Vector2Int[] jumps = new Vector2Int[0];
        [SerializeField] private Vector2Int[] slides = new Vector2Int[0];
        
        [SerializeField] private Sprite whiteSprite;
        [SerializeField] private Sprite blackSprite;

        private PieceDefinition cached;

        public PieceDefinition ToDefinition()
        {
            if (cached == null)
            {
                cached = new PieceDefinition(displayName, PieceType.Custom,value, ToCoords(jumps), ToCoords(slides), CreateAbilities());
            }
            return cached;
        }

        public Sprite GetSprite(Side side)
        {
            return side == Side.White ? whiteSprite : blackSprite;
        }

        private void OnValidate()
        {
            cached = null;
        }

        private Coord[] ToCoords(Vector2Int[] vectors)
        {
            if (vectors == null)
                return null;
            Coord[] coords = new Coord[vectors.Length];
            for (int i = 0; i < vectors.Length; i++)
                coords[i] = new Coord(vectors[i].x, vectors[i].y);
            return coords;
            
        }
        private Ability[] CreateAbilities()
        {
            var result = new List<Ability>();
            
            if (abilities==null)
                return result.ToArray();

            foreach (AbilityAsset asset in abilities)
            {
                if (asset != null)
                    result.Add(asset.CreateAbility());
            }
            return result.ToArray();
        }
    }

}
