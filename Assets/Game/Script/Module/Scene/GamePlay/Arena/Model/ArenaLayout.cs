using System;
using System.Collections.Generic;
using UnityEngine;

namespace Roguelike.Module.Arena
{
    // Decides what goes on every tile. The same settings and seed always give the same layout.
    public class ArenaLayout
    {
        public const int WallThickness = 2;
        // Enemies walk straight at the player, so solid props stay far enough apart to slip between.
        public const int SolidSpacing = 3;
        public const int ClearStartRadius = 4;

        private const int PlacementAttempts = 80;
        private const int WallMargin = 3;
        private const int PieceMargin = 2;
        private const float PatchTileSize = 5f;
        private const double WornEdgeChance = 0.35;

        public List<ArenaCell> Cells { get; } = new List<ArenaCell>();
        public List<ArenaPlacedProp> Props { get; } = new List<ArenaPlacedProp>();
        public RectInt Inside { get; }

        private readonly System.Random _random;
        private readonly Dictionary<string, ArenaProp> _propBySymbol = new Dictionary<string, ArenaProp>();
        private readonly HashSet<Vector2Int> _paved = new HashSet<Vector2Int>();
        private readonly HashSet<Vector2Int> _occupied = new HashSet<Vector2Int>();
        private readonly List<Vector2Int> _solids = new List<Vector2Int>();
        private readonly List<RectInt> _pieces = new List<RectInt>();

        public ArenaLayout(Vector2Int size, IList<ArenaProp> props, IList<ArenaSetPiece> setPieces, int seed)
        {
            _random = new System.Random(seed);
            Inside = new RectInt(-size.x / 2, -size.y / 2, size.x, size.y);

            foreach (ArenaProp prop in props)
            {
                if (!string.IsNullOrEmpty(prop.Symbol)) _propBySymbol[prop.Symbol] = prop;
            }
            foreach (ArenaSetPiece piece in setPieces) PlacePiece(piece);
            foreach (ArenaProp prop in props) Scatter(prop);
        }

        // Kept apart from the constructor, so the layout does not depend on how many sprites there are.
        public void FillGround(float patchCoverage, Func<ArenaGround, int> variantCount)
        {
            Cells.Clear();
            float[,] noise = CreateNoise();
            float patchLevel = FindLevel(noise, patchCoverage);

            for (int x = Inside.xMin - WallThickness; x < Inside.xMax + WallThickness; x++)
            {
                for (int y = Inside.yMin - WallThickness; y < Inside.yMax + WallThickness; y++)
                {
                    Vector2Int position = new Vector2Int(x, y);
                    ArenaGround ground = GetGround(position, noise, patchLevel);
                    int variant = _random.Next(Mathf.Max(1, variantCount(ground)));
                    Cells.Add(new ArenaCell { Position = position, Ground = ground, Variant = variant });
                }
            }
        }

        private ArenaGround GetGround(Vector2Int position, float[,] noise, float patchLevel)
        {
            if (!Inside.Contains(position))
            {
                RectInt inner = new RectInt(Inside.xMin - 1, Inside.yMin - 1, Inside.width + 2, Inside.height + 2);
                return inner.Contains(position) ? ArenaGround.Wall : ArenaGround.WallTop;
            }
            if (_paved.Contains(position) && !IsWornEdge(position)) return ArenaGround.Paving;
            float value = noise[position.x - Inside.xMin, position.y - Inside.yMin];
            return value > patchLevel ? ArenaGround.Patch : ArenaGround.Floor;
        }

        // Some paving at the rim is missing, so the set pieces look old and not cut out.
        private bool IsWornEdge(Vector2Int position)
        {
            if (_occupied.Contains(position)) return false;

            bool isEdge = !_paved.Contains(new Vector2Int(position.x + 1, position.y))
                || !_paved.Contains(new Vector2Int(position.x - 1, position.y))
                || !_paved.Contains(new Vector2Int(position.x, position.y + 1))
                || !_paved.Contains(new Vector2Int(position.x, position.y - 1));
            return isEdge && _random.NextDouble() < WornEdgeChance;
        }

        private void PlacePiece(ArenaSetPiece piece)
        {
            int height = piece.Rows.Length;
            int width = 0;
            foreach (string row in piece.Rows) width = Mathf.Max(width, row.Length);

            if (piece.AtStart)
            {
                Stamp(piece, new RectInt(-width / 2, -height / 2, width, height));
                return;
            }

            for (int i = 0; i < piece.Count; i++)
            {
                for (int attempt = 0; attempt < PlacementAttempts; attempt++)
                {
                    RectInt area = new RectInt(
                        _random.Next(Inside.xMin + WallMargin, Mathf.Max(Inside.xMin + WallMargin, Inside.xMax - WallMargin - width) + 1),
                        _random.Next(Inside.yMin + WallMargin, Mathf.Max(Inside.yMin + WallMargin, Inside.yMax - WallMargin - height) + 1),
                        width, height);
                    if (!IsFree(area)) continue;
                    Stamp(piece, area);
                    break;
                }
            }
        }

        private bool IsFree(RectInt area)
        {
            if (area.xMax > Inside.xMax || area.yMax > Inside.yMax) return false;

            RectInt padded = new RectInt(area.xMin - PieceMargin, area.yMin - PieceMargin, area.width + PieceMargin * 2, area.height + PieceMargin * 2);
            RectInt start = new RectInt(-ClearStartRadius, -ClearStartRadius, ClearStartRadius * 2, ClearStartRadius * 2);
            if (padded.Overlaps(start)) return false;
            foreach (RectInt other in _pieces)
            {
                if (padded.Overlaps(other)) return false;
            }
            return true;
        }

        private void Stamp(ArenaSetPiece piece, RectInt area)
        {
            _pieces.Add(area);
            for (int row = 0; row < piece.Rows.Length; row++)
            {
                for (int column = 0; column < piece.Rows[row].Length; column++)
                {
                    char symbol = piece.Rows[row][column];
                    if (symbol == ' ') continue;

                    Vector2Int position = new Vector2Int(area.xMin + column, area.yMax - 1 - row);
                    _paved.Add(position);
                    if (_propBySymbol.TryGetValue(symbol.ToString(), out ArenaProp prop)) AddProp(prop, position);
                }
            }
        }

        private void Scatter(ArenaProp prop)
        {
            for (int i = 0; i < prop.Scattered; i++)
            {
                for (int attempt = 0; attempt < PlacementAttempts; attempt++)
                {
                    Vector2Int position = new Vector2Int(
                        _random.Next(Inside.xMin + 1, Inside.xMax - 1),
                        _random.Next(Inside.yMin + 1, Inside.yMax - 1));
                    if (_paved.Contains(position) || _occupied.Contains(position)) continue;
                    if (prop.Solid && !HasRoomForSolid(position)) continue;
                    AddProp(prop, position);
                    break;
                }
            }
        }

        private bool HasRoomForSolid(Vector2Int position)
        {
            if (Distance(position, Vector2Int.zero) <= ClearStartRadius) return false;
            foreach (Vector2Int solid in _solids)
            {
                if (Distance(position, solid) < SolidSpacing) return false;
            }
            return true;
        }

        private void AddProp(ArenaProp prop, Vector2Int position)
        {
            int variants = prop.Sprites == null || prop.FramesPerSecond > 0f ? 1 : Mathf.Max(1, prop.Sprites.Length);
            Props.Add(new ArenaPlacedProp { Position = position, Prop = prop, Variant = _random.Next(variants) });
            _occupied.Add(position);
            if (prop.Solid) _solids.Add(position);
        }

        private static int Distance(Vector2Int a, Vector2Int b)
        {
            return Mathf.Max(Mathf.Abs(a.x - b.x), Mathf.Abs(a.y - b.y));
        }

        // Smoothed random values, so patches come out as blobs and not as single tiles.
        private float[,] CreateNoise()
        {
            int columns = Mathf.CeilToInt(Inside.width / PatchTileSize) + 2;
            int rows = Mathf.CeilToInt(Inside.height / PatchTileSize) + 2;
            float[,] corners = new float[columns, rows];
            for (int x = 0; x < columns; x++)
            {
                for (int y = 0; y < rows; y++) corners[x, y] = (float)_random.NextDouble();
            }

            float[,] noise = new float[Inside.width, Inside.height];
            for (int x = 0; x < Inside.width; x++)
            {
                for (int y = 0; y < Inside.height; y++)
                {
                    int column = (int)(x / PatchTileSize);
                    int row = (int)(y / PatchTileSize);
                    float tx = Mathf.SmoothStep(0f, 1f, x / PatchTileSize - column);
                    float ty = Mathf.SmoothStep(0f, 1f, y / PatchTileSize - row);
                    float bottom = Mathf.Lerp(corners[column, row], corners[column + 1, row], tx);
                    float top = Mathf.Lerp(corners[column, row + 1], corners[column + 1, row + 1], tx);
                    noise[x, y] = Mathf.Lerp(bottom, top, ty) + (float)_random.NextDouble() * 0.12f;
                }
            }
            return noise;
        }

        private static float FindLevel(float[,] noise, float coverage)
        {
            if (coverage <= 0f) return float.MaxValue;
            if (coverage >= 1f) return float.MinValue;

            List<float> values = new List<float>();
            foreach (float value in noise) values.Add(value);
            values.Sort();
            return values[Mathf.Clamp((int)(values.Count * (1f - coverage)), 0, values.Count - 1)];
        }
    }
}
