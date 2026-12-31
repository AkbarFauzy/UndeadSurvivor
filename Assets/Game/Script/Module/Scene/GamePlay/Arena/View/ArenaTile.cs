using UnityEngine;
using UnityEngine.Tilemaps;

namespace Roguelike.Module.Arena
{
    // Made in code while the arena is built, so the sprites do not each need a tile asset.
    public class ArenaTile : Tile
    {
        private Sprite[] _frames;
        private float _framesPerSecond;

        public static ArenaTile Create(Sprite sprite)
        {
            ArenaTile tile = CreateInstance<ArenaTile>();
            tile.sprite = sprite;
            tile.colliderType = ColliderType.None;
            return tile;
        }

        public static ArenaTile Create(Sprite[] frames, float framesPerSecond)
        {
            ArenaTile tile = Create(frames[0]);
            tile._frames = frames;
            tile._framesPerSecond = framesPerSecond;
            return tile;
        }

        public override bool GetTileAnimationData(Vector3Int position, ITilemap tilemap, ref TileAnimationData data)
        {
            if (_frames == null) return false;

            data.animatedSprites = _frames;
            data.animationSpeed = _framesPerSecond;
            // Neighbouring torches should not flicker in step.
            data.animationStartTime = Mathf.Abs(position.x * 7 + position.y * 3) % _frames.Length / _framesPerSecond;
            return true;
        }
    }
}
