using System.Linq;
using System.Collections.Generic;
using Chess.Core;
using Chess.Data;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Chess.Presentation
{
    public class BoardView : MonoBehaviour
    {
        [SerializeField] private Sprite squareSprite;
        [SerializeField] private Color lightColor = new Color(0.9f, 0.85f, 0.71f);
        [SerializeField] private Color darkColor = new Color(0.55f, 0.40f, 0.30f);

        [SerializeField] private Sprite[] whiteSprites = new Sprite[6];
        [SerializeField] private Sprite[] blackSprites = new Sprite[6];

        [SerializeField] private Color highlightColor = new Color(0.3f, 0.8f, 0.3f, 0.5f);


        // Les pièces spéciales que cette vue sait dessiner.
        [SerializeField] private PieceDefinitionAsset[] customPieces = new PieceDefinitionAsset[0];

        [SerializeField] private Sprite shieldSprite;
        [SerializeField] private Color shieldColor = new Color(0.4f, 0.7f, 1f);

        // Pour retrouver l'asset (et donc le sprite) d'une définition.
        private readonly Dictionary<PieceDefinition, PieceDefinitionAsset> _customAssets =
            new Dictionary<PieceDefinition, PieceDefinitionAsset>();

        private readonly List<GameObject> _highlightObjects = new List<GameObject>();
        private readonly List<GameObject> _pieceObjects = new List<GameObject>();
        

        public static Vector3 ToWorld(Coord c)
        {
            return new Vector3(c.File, c.Rank, 0f);
        }

        private void Start()
        {
            CreateSquare(Board.DefaultSize);
        }

        private void Awake()
        {
            foreach (PieceDefinitionAsset asset in customPieces)
            {
                if (asset != null)
                    _customAssets[asset.ToDefinition()] = asset; // clé : la définition ; valeur : l'asset
            }
        }

        public void Refresh(Board board)
        {
            foreach (GameObject obj in _pieceObjects)
                Destroy(obj);
            _pieceObjects.Clear();

            foreach (var (coord, piece) in board.AllPieces())
            {
                GameObject pieceObject = new GameObject($"{piece} {coord}");
                pieceObject.transform.SetParent(transform);
                pieceObject.transform.position = ToWorld(coord);

                SpriteRenderer sr = pieceObject.AddComponent<SpriteRenderer>();
                sr.sprite = GetSprite(piece);
                sr.sortingOrder = 2;

                _pieceObjects.Add(pieceObject);
                if (piece.HasShield)
                    AddShieldIndicator(pieceObject.transform);
            }
        }

        private void AddShieldIndicator(Transform pieceransform)
        {
            GameObject shield = new GameObject("Shield");

            shield.transform.SetParent(pieceransform, false);
            shield.transform.localPosition = new Vector3(0.3f, 0.3f, 0f);
            shield.transform.localScale = new Vector3(0.3f, 0.3f, 1f);

            SpriteRenderer sr = shield.AddComponent<SpriteRenderer>();
            sr.sprite = shieldSprite;
            sr.color = shieldColor;
            sr.sortingOrder = 3;
        }

        private Sprite GetSprite(Piece piece)
        {
            if (piece.Type == PieceType.Custom)
            {
                if (_customAssets.TryGetValue(piece.Definition, out PieceDefinitionAsset asset))
                    return asset.GetSprite(piece.Side);

                Debug.LogWarning($"Aucun asset dans Custom Pieces pour « {piece.Definition.Name} ».");
                return null;
            }

            // Pièce classique : comme avant.
            Sprite[] sprites = piece.Side == Side.White ? whiteSprites : blackSprites;
            return sprites[(int)piece.Type];
        }

        private void CreateSquare(int size)
        {
            for (int file = 0; file < size; file++)
            {
                for (int rank = 0; rank < size; rank++)
                {
                    Coord coord = new Coord(file, rank);

                    GameObject square = new GameObject(coord.ToString());

                    square.transform.SetParent(transform);
                    square.transform.position = ToWorld(coord);

                    SpriteRenderer sr = square.AddComponent<SpriteRenderer>();
                    sr.sprite = squareSprite;

                    bool isDark = (file + rank) % 2 == 0;
                    sr.color = isDark ? darkColor : lightColor;
                }
            }
        }

        public void ShowHighlights(List<Move> moves)
        {
            // De chaque coup, on ne garde que sa case d'arrivée.
            ShowSquareHighlights(moves.Select(move => move.To));
        }

        /// <summary>Surligne une liste de cases.</summary>
        public void ShowSquareHighlights(IEnumerable<Coord> squares)
        {
            ClearHighlights();

            foreach (Coord square in squares)
            {
                GameObject highlight = new GameObject($"Highlight {square}");
                highlight.transform.SetParent(transform);
                highlight.transform.position = ToWorld(square);

                SpriteRenderer sr = highlight.AddComponent<SpriteRenderer>();
                sr.sprite = squareSprite;
                sr.color = highlightColor;
                sr.sortingOrder = 1;   // au-dessus des cases, sous les pièces

                _highlightObjects.Add(highlight);
            }
        }

        public void ClearHighlights()
        {
            foreach (GameObject obj in _highlightObjects)
                Destroy(obj);
            _highlightObjects.Clear();
        }
        public Coord ScreenToCoord()
        {
            Vector2 screen = Mouse.current.position.ReadValue();
            Vector3 world = Camera.main.ScreenToWorldPoint(new Vector3(screen.x, screen.y, 0f));
            return new Coord(Mathf.RoundToInt(world.x), Mathf.RoundToInt(world.y));
        }
    }
}