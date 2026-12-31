using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using Agate.MVC.Base;

namespace Roguelike.Module.Arena
{
    public class ArenaView : ObjectView<IArenaModel>
    {
        private const int GlowOrder = -6;
        private const int VignetteOrder = 50;
        private const float SolidRadius = 0.42f;
        private const float BorderThickness = 4f;

        public ArenaScriptableObject DefaultArena;
        public BoxCollider2D Bounds;
        [SerializeField] private Tilemap Ground;
        [SerializeField] private Tilemap Walls;
        [SerializeField] private Tilemap Shadows;
        [SerializeField] private Tilemap Props;
        [SerializeField] private GameObject Border;
        [SerializeField] private GameObject Solids;

        private readonly Dictionary<Sprite, ArenaTile> _tiles = new Dictionary<Sprite, ArenaTile>();
        private readonly Dictionary<ArenaProp, ArenaTile> _animatedTiles = new Dictionary<ArenaProp, ArenaTile>();
        private readonly List<Object> _created = new List<Object>();
        private Material _glowMaterial;
        private Transform _vignette;
        private Camera _camera;

        protected override void InitRenderModel(IArenaModel model)
        {
            ArenaScriptableObject arena = model.Arena;
            Ground.color = arena.GroundColor;
            Walls.color = arena.WallColor;
            Props.color = arena.PropColor;

            DrawGround(arena, model.Layout);
            DrawShadows(arena, model.Layout.Inside);
            DrawProps(model.Layout);
            BuildBorder(model.Layout.Inside);
            BuildLight(arena, model.Layout);
        }

        protected override void UpdateRenderModel(IArenaModel model)
        {

        }

        private void DrawGround(ArenaScriptableObject arena, ArenaLayout layout)
        {
            foreach (ArenaCell cell in layout.Cells)
            {
                Sprite[] sprites = ArenaModel.GetSprites(arena, cell.Ground);
                if (sprites.Length == 0) continue;

                bool isWall = cell.Ground == ArenaGround.Wall || cell.Ground == ArenaGround.WallTop;
                (isWall ? Walls : Ground).SetTile((Vector3Int)cell.Position, GetTile(sprites[cell.Variant]));
            }
        }

        // Each tilemap holds one shadow per tile, so the corners keep only the north one.
        private void DrawShadows(ArenaScriptableObject arena, RectInt inside)
        {
            for (int y = inside.yMin; y < inside.yMax; y++)
            {
                if (arena.ShadowWest != null) Shadows.SetTile(new Vector3Int(inside.xMin, y, 0), GetTile(arena.ShadowWest));
                if (arena.ShadowEast != null) Shadows.SetTile(new Vector3Int(inside.xMax - 1, y, 0), GetTile(arena.ShadowEast));
            }
            if (arena.ShadowNorth == null) return;
            for (int x = inside.xMin; x < inside.xMax; x++)
            {
                Shadows.SetTile(new Vector3Int(x, inside.yMax - 1, 0), GetTile(arena.ShadowNorth));
            }
        }

        private void DrawProps(ArenaLayout layout)
        {
            foreach (ArenaPlacedProp placed in layout.Props)
            {
                ArenaProp prop = placed.Prop;
                ArenaTile tile = prop.FramesPerSecond > 0f ? GetAnimatedTile(prop) : GetTile(prop.Sprites[placed.Variant]);
                Props.SetTile((Vector3Int)placed.Position, tile);
                if (!prop.Solid) continue;

                CircleCollider2D solid = Solids.AddComponent<CircleCollider2D>();
                solid.radius = SolidRadius;
                solid.offset = placed.Position + new Vector2(0.5f, 0.4f);
            }
        }

        // Keeps the player in, while enemies may still walk in from outside.
        private void BuildBorder(RectInt inside)
        {
            Bounds.offset = inside.center;
            Bounds.size = inside.size + Vector2.one * ArenaLayout.WallThickness * 2f;

            Vector2 half = (Vector2)inside.size * 0.5f + Vector2.one * BorderThickness * 0.5f;
            Vector2 wide = new Vector2(inside.width + BorderThickness * 2f, BorderThickness);
            Vector2 tall = new Vector2(BorderThickness, inside.height + BorderThickness * 2f);
            AddBorder(inside.center + new Vector2(0f, half.y), wide);
            AddBorder(inside.center - new Vector2(0f, half.y), wide);
            AddBorder(inside.center + new Vector2(half.x, 0f), tall);
            AddBorder(inside.center - new Vector2(half.x, 0f), tall);
        }

        private void AddBorder(Vector2 centre, Vector2 size)
        {
            BoxCollider2D side = Border.AddComponent<BoxCollider2D>();
            side.offset = centre;
            side.size = size;
        }

        private void BuildLight(ArenaScriptableObject arena, ArenaLayout layout)
        {
            MeshRenderer glow = CreateMeshObject("Glow", transform, ArenaLightMesh.CreateGlows(layout.Props), GlowOrder);
            _glowMaterial = glow.sharedMaterial;

            _camera = Camera.main;
            if (_camera == null) return;
            // The camera sits one unit in front of the ground.
            _vignette = CreateMeshObject("Vignette", _camera.transform, ArenaLightMesh.CreateVignette(arena.Vignette), VignetteOrder).transform;
            _vignette.localPosition = new Vector3(0f, 0f, 0.5f);
            FitVignette();
        }

        private MeshRenderer CreateMeshObject(string objectName, Transform parent, Mesh mesh, int order)
        {
            GameObject meshObject = new GameObject(objectName, typeof(MeshFilter), typeof(MeshRenderer));
            meshObject.transform.SetParent(parent, false);
            meshObject.GetComponent<MeshFilter>().sharedMesh = mesh;

            MeshRenderer meshRenderer = meshObject.GetComponent<MeshRenderer>();
            meshRenderer.sharedMaterial = new Material(Shader.Find("Sprites/Default"));
            meshRenderer.sortingOrder = order;
            _created.Add(mesh);
            _created.Add(meshRenderer.sharedMaterial);
            return meshRenderer;
        }

        private void Update()
        {
            if (_glowMaterial != null)
            {
                float flicker = 0.85f + 0.15f * Mathf.PerlinNoise(Time.time * 4f, 0f);
                _glowMaterial.color = new Color(1f, 1f, 1f, flicker);
            }
            if (_vignette != null) FitVignette();
        }

        private void FitVignette()
        {
            float height = _camera.orthographicSize;
            _vignette.localScale = new Vector3(height * _camera.aspect, height, 1f);
        }

        private ArenaTile GetTile(Sprite sprite)
        {
            if (!_tiles.TryGetValue(sprite, out ArenaTile tile))
            {
                tile = ArenaTile.Create(sprite);
                _tiles.Add(sprite, tile);
                _created.Add(tile);
            }
            return tile;
        }

        private ArenaTile GetAnimatedTile(ArenaProp prop)
        {
            if (!_animatedTiles.TryGetValue(prop, out ArenaTile tile))
            {
                tile = ArenaTile.Create(prop.Sprites, prop.FramesPerSecond);
                _animatedTiles.Add(prop, tile);
                _created.Add(tile);
            }
            return tile;
        }

        private void OnDestroy()
        {
            foreach (Object created in _created) Destroy(created);
        }
    }
}
