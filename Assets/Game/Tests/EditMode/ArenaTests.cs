using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using Roguelike.Module.Arena;
using Roguelike.Module.MapProgress;

namespace Roguelike.Tests
{
    public class ArenaTests
    {
        private const int Seeds = 25;

        private static IEnumerable<ArenaScriptableObject> Arenas()
        {
            return Resources.Load<MapListScriptableObject>("Prefab/Map/MapList").Maps.Select(map => map.Arena);
        }

        private static ArenaLayout NewLayout(ArenaScriptableObject arena, int seed)
        {
            return new ArenaLayout(arena.Size, arena.Props, arena.SetPieces, seed);
        }

        private static int Distance(Vector2Int a, Vector2Int b)
        {
            return Mathf.Max(Mathf.Abs(a.x - b.x), Mathf.Abs(a.y - b.y));
        }

        [Test]
        public void Layout_SameSeedGivesTheSameArena()
        {
            var arena = Arenas().First();
            var first = NewLayout(arena, 7);
            var second = NewLayout(arena, 7);
            first.FillGround(0.3f, ground => 5);
            second.FillGround(0.3f, ground => 5);

            CollectionAssert.AreEqual(first.Props.Select(prop => prop.Position), second.Props.Select(prop => prop.Position));
            CollectionAssert.AreEqual(first.Cells, second.Cells);
        }

        [Test]
        public void Layout_FillsEveryTileOnce()
        {
            var layout = NewLayout(Arenas().First(), 7);
            layout.FillGround(0.3f, ground => 5);

            int walls = ArenaLayout.WallThickness * 2;
            Assert.AreEqual((layout.Inside.width + walls) * (layout.Inside.height + walls), layout.Cells.Count);
            Assert.AreEqual(layout.Cells.Count, layout.Cells.Select(cell => cell.Position).Distinct().Count());
        }

        [Test]
        public void Arenas_KeepRoomForEnemiesAndTheStart()
        {
            foreach (var arena in Arenas())
            {
                for (int seed = 0; seed < Seeds; seed++)
                {
                    var layout = NewLayout(arena, seed);
                    var solids = layout.Props.Where(prop => prop.Prop.Solid).Select(prop => prop.Position).ToList();

                    Assert.IsTrue(layout.Props.All(prop => layout.Inside.Contains(prop.Position)), arena.name);
                    Assert.IsTrue(solids.All(solid => Distance(solid, Vector2Int.zero) > ArenaLayout.ClearStartRadius), arena.name);
                    for (int i = 0; i < solids.Count; i++)
                    {
                        for (int j = 0; j < i; j++)
                        {
                            Assert.GreaterOrEqual(Distance(solids[i], solids[j]), ArenaLayout.SolidSpacing, arena.name);
                        }
                    }
                }
            }
        }

        [Test]
        public void ArenaAssets_HaveAllTheirSprites()
        {
            foreach (var arena in Arenas())
            {
                Assert.IsNotNull(arena);
                foreach (ArenaGround ground in System.Enum.GetValues(typeof(ArenaGround)))
                {
                    var sprites = ArenaModel.GetSprites(arena, ground);
                    Assert.IsNotEmpty(sprites, arena.name + " " + ground);
                    CollectionAssert.AllItemsAreNotNull(sprites, arena.name + " " + ground);
                }
                foreach (var prop in arena.Props)
                {
                    Assert.IsNotEmpty(prop.Sprites, arena.name + " " + prop.Symbol);
                    CollectionAssert.AllItemsAreNotNull(prop.Sprites, arena.name + " " + prop.Symbol);
                }

                var symbols = arena.Props.Select(prop => prop.Symbol).ToList();
                CollectionAssert.AllItemsAreUnique(symbols, arena.name);
                string letters = string.Concat(arena.SetPieces.SelectMany(piece => piece.Rows)).Replace(" ", "").Replace(".", "");
                Assert.IsTrue(letters.All(letter => symbols.Contains(letter.ToString())), arena.name);
            }
        }
    }
}
