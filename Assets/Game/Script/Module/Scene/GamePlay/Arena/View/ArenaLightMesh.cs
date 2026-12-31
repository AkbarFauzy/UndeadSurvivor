using System.Collections.Generic;
using UnityEngine;

namespace Roguelike.Module.Arena
{
    // Soft light and darkness from vertex colours, so no extra textures are needed.
    public static class ArenaLightMesh
    {
        private const int Segments = 32;
        private static readonly float[] VignetteRadius = { 0.65f, 0.85f, 1.05f, 1.25f, 1.6f };
        private static readonly float[] VignetteAlpha = { 0f, 0.15f, 0.45f, 0.8f, 1f };
        private static readonly float[] GlowRadius = { 0f, 0.3f, 0.6f, 1f };
        private static readonly float[] GlowAlpha = { 1f, 0.65f, 0.25f, 0f };

        public static Mesh CreateGlows(IEnumerable<ArenaPlacedProp> props)
        {
            List<Vector3> vertices = new List<Vector3>();
            List<Color> colors = new List<Color>();
            List<int> triangles = new List<int>();
            foreach (ArenaPlacedProp placed in props)
            {
                if (placed.Prop.GlowRadius <= 0f) continue;
                Vector2 centre = placed.Position + new Vector2(0.5f, 0.5f);
                AddRings(vertices, colors, triangles, centre, placed.Prop.GlowRadius, placed.Prop.Glow, GlowRadius, GlowAlpha);
            }
            return CreateMesh(vertices, colors, triangles);
        }

        // Covers a screen that runs from -1 to 1 on both axes.
        public static Mesh CreateVignette(Color color)
        {
            List<Vector3> vertices = new List<Vector3>();
            List<Color> colors = new List<Color>();
            List<int> triangles = new List<int>();
            AddRings(vertices, colors, triangles, Vector2.zero, 1f, color, VignetteRadius, VignetteAlpha);
            return CreateMesh(vertices, colors, triangles);
        }

        private static void AddRings(List<Vector3> vertices, List<Color> colors, List<int> triangles,
            Vector2 centre, float size, Color color, float[] radii, float[] alphas)
        {
            int first = vertices.Count;
            for (int ring = 0; ring < radii.Length; ring++)
            {
                Color ringColor = new Color(color.r, color.g, color.b, color.a * alphas[ring]);
                for (int i = 0; i < Segments; i++)
                {
                    float angle = Mathf.PI * 2f * i / Segments;
                    vertices.Add(centre + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (radii[ring] * size));
                    colors.Add(ringColor);
                }
            }
            for (int ring = 0; ring < radii.Length - 1; ring++)
            {
                for (int i = 0; i < Segments; i++)
                {
                    int a = first + ring * Segments + i;
                    int b = first + ring * Segments + (i + 1) % Segments;
                    triangles.AddRange(new[] { a, a + Segments, b, b, a + Segments, b + Segments });
                }
            }
        }

        private static Mesh CreateMesh(List<Vector3> vertices, List<Color> colors, List<int> triangles)
        {
            Mesh mesh = new Mesh();
            if (vertices.Count > 65535) mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.SetVertices(vertices);
            mesh.SetColors(colors);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
