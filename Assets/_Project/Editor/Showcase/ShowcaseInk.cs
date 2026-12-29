// SHOWCASE INK — one temporary mesh that is drawn new in every frame: areas, lines that face the camera, circles, boxes. Vertex
// colours, see-through, not saved. Used by ShowcaseSenses. Editor-only.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace Axiom.EditorTools
{
    public sealed class ShowcaseInk : IDisposable
    {
        private readonly Mesh mesh = new Mesh { indexFormat = IndexFormat.UInt32, hideFlags = HideFlags.DontSave };
        private readonly GameObject holder = new GameObject("ShowcaseInk") { hideFlags = HideFlags.DontSave };
        private readonly Material material;
        private readonly List<Vector3> corners = new List<Vector3>();
        private readonly List<Color> colours = new List<Color>();
        private readonly List<int> triangles = new List<int>();
        private Vector3 camera;

        public ShowcaseInk()
        {
            material = new Material(Shader.Find("Hidden/Internal-Colored")) { hideFlags = HideFlags.DontSave, renderQueue = 3100 };
            material.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
            material.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
            material.SetInt("_Cull", (int)CullMode.Off);
            material.SetInt("_ZWrite", 0);
            holder.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = holder.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }

        public void Dispose()
        {
            if (holder != null) Object.Destroy(holder);
            Object.Destroy(mesh);
            Object.Destroy(material);
        }

        public void Begin(Vector3 from)
        {
            camera = from;
            corners.Clear();
            colours.Clear();
            triangles.Clear();
        }

        public void End()
        {
            mesh.Clear();
            mesh.SetVertices(corners);
            mesh.SetColors(colours);
            mesh.SetTriangles(triangles, 0, false);
            mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 2000f); // never culled
        }

        // a-b is the inner edge (first colour), c-d the outer one.
        public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Color inner, Color outer)
        {
            int n = corners.Count;
            corners.Add(a); corners.Add(b); corners.Add(c); corners.Add(d);
            colours.Add(inner); colours.Add(inner); colours.Add(outer); colours.Add(outer);
            triangles.Add(n); triangles.Add(n + 1); triangles.Add(n + 2);
            triangles.Add(n); triangles.Add(n + 2); triangles.Add(n + 3);
        }

        public void Line(Vector3 a, Vector3 b, Color colour, float width)
        {
            Vector3 middle = (a + b) * 0.5f, side = Vector3.Cross(b - a, middle - camera).normalized * width * Mathf.Max(0.5f, Vector3.Distance(middle, camera) / 14f);
            Quad(a - side, a + side, b + side, b - side, colour, colour);
        }

        public void Dashes(Vector3 a, Vector3 b, Color colour, float width)
        {
            float length = Vector3.Distance(a, b);
            for (float at = 0f; at < length; at += 0.7f) Line(Vector3.Lerp(a, b, at / length), Vector3.Lerp(a, b, Mathf.Min(1f, (at + 0.4f) / length)), colour, width);
        }

        public void Dot(Vector3 at, Color colour, float size)
        {
            Vector3 way = (camera - at).normalized, right = Vector3.Cross(Vector3.up, way).normalized * size, up = Vector3.Cross(way, right);
            Quad(at - right, at + up, at + right, at - up, colour, colour);
        }

        public void Circle(Vector3 middle, float radius, Color colour, float width)
        {
            const int Steps = 72;
            Vector3 before = middle + Vector3.forward * radius;
            for (int i = 1; i <= Steps; i++)
            {
                Vector3 next = middle + Quaternion.Euler(0f, i * 360f / Steps, 0f) * Vector3.forward * radius;
                Line(before, next, colour, width);
                before = next;
            }
        }

        public void Box(BoxCollider box, Color colour)
        {
            Vector3 P(float x, float y, float z) => box.transform.TransformPoint(box.center + Vector3.Scale(box.size * 0.5f, new Vector3(x, y, z)));
            var fill = new Color(colour.r, colour.g, colour.b, 0.2f);
            Quad(P(-1, -0.95f, -1), P(1, -0.95f, -1), P(1, -0.95f, 1), P(-1, -0.95f, 1), fill, fill);
            for (int s = -1; s <= 1; s += 2)
            {
                Line(P(-1, s * 0.95f, -1), P(1, s * 0.95f, -1), colour, 0.025f);
                Line(P(1, s * 0.95f, -1), P(1, s * 0.95f, 1), colour, 0.025f);
                Line(P(1, s * 0.95f, 1), P(-1, s * 0.95f, 1), colour, 0.025f);
                Line(P(-1, s * 0.95f, 1), P(-1, s * 0.95f, -1), colour, 0.025f);
                Line(P(s, -0.95f, -1), P(s, 0.95f, -1), colour, 0.025f);
                Line(P(s, -0.95f, 1), P(s, 0.95f, 1), colour, 0.025f);
            }
        }

        // Where the game's own camera stands and what it sees (for the picture from outside).
        public void Camera(Camera game, float length, Color colour)
        {
            Transform t = game.transform;
            float up = Mathf.Tan(game.fieldOfView * 0.5f * Mathf.Deg2Rad) * length, side = up * game.aspect;
            Vector3 P(float x, float y) => t.position + t.forward * length + t.right * (x * side) + t.up * (y * up);
            Vector3[] far = { P(-1, -1), P(1, -1), P(1, 1), P(-1, 1) };
            for (int i = 0; i < 4; i++)
            {
                Line(t.position, far[i], colour, 0.02f);
                Line(far[i], far[(i + 1) % 4], colour, 0.02f);
            }
            Dot(t.position, colour, 0.12f);
        }
    }
}
