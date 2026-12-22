using System.Collections.Generic;
using UnityEngine;

namespace SevenDaysNorth
{
    // Independent faces give the canopy and stone their flat shading.
    internal sealed class Facets
    {
        readonly List<Vector3> vertices = new List<Vector3>();
        readonly List<Color32> colors = new List<Color32>();

        public void Triangle(Vector3 a, Vector3 b, Vector3 c, Color color)
        {
            vertices.Add(a);
            vertices.Add(b);
            vertices.Add(c);
            Color32 tint = QualitySettings.activeColorSpace == ColorSpace.Linear ? color.linear : color;
            colors.Add(tint);
            colors.Add(tint);
            colors.Add(tint);
        }

        public void Round(Vector3 foot, float radius, float height, Color color, float top = 0, int sides = 7)
        {
            Vector3 up = Vector3.up * height;
            Vector3 Ring(int i)
            {
                float angle = i * 2 * Mathf.PI / sides;
                return new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle));
            }
            for (int i = 0; i < sides; i++)
            {
                Vector3 a = foot + Ring(i) * radius, b = foot + Ring(i+1) * radius;
                Vector3 c = foot + up + Ring(i) * top, d = foot + up + Ring(i+1) * top;
                Triangle(a, c, b, color);
                if (top > 0)
                {
                    Triangle(b, c, d, color);
                    Triangle(foot + up, d, c, color);
                }
                Triangle(foot, a, b, color);
            }
        }

        public bool Empty => vertices.Count == 0;

        public Mesh Finish(string name)
        {
            var mesh = new Mesh { name = name, hideFlags = HideFlags.DontSave };
            if (vertices.Count > 65535) mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.SetVertices(vertices);
            mesh.SetColors(colors);
            int[] indices = new int[vertices.Count];
            for (int i = 0; i < indices.Length; i++) indices[i] = i;
            mesh.triangles = indices;
            mesh.RecalculateNormals();
            return mesh;
        }
    }
}
