// Flat sheets as mesh assets: the cloth of a flag, a piece of a picture on the blackboard. The sheet lies in the XY plane, its
// top left corner at the origin, and is seen from -Z. Saved to Art/Models/Generated and rebuilt in place on every run.
using UnityEditor;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class SheetMesh
    {
        // uv: the part of the picture it shows. depth: how far a shader may move the points along Z (for culling).
        public static Mesh Make(string name, Vector2 size, Rect uv, int columns = 1, int rows = 1, float depth = 0f)
        {
            string path = $"Assets/_Project/Art/Models/Generated/{name}.asset";
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            bool isNew = mesh == null;
            if (isNew) mesh = new Mesh();
            mesh.Clear();

            int across = columns + 1;
            var points = new Vector3[across * (rows + 1)];
            var uvs = new Vector2[points.Length];
            var normals = new Vector3[points.Length];
            var triangles = new int[columns * rows * 6];
            for (int i = 0; i < points.Length; i++)
            {
                float u = i % across / (float)columns, v = i / across / (float)rows; // v: from the top
                points[i] = new Vector3(u * size.x, -v * size.y, 0f);
                uvs[i] = new Vector2(uv.x + u * uv.width, uv.y + (1f - v) * uv.height);
                normals[i] = Vector3.back;
            }
            for (int q = 0, t = 0; q < columns * rows; q++)
            {
                int a = q / columns * across + q % columns, below = a + across;
                foreach (int corner in new[] { a, a + 1, below, below, a + 1, below + 1 }) triangles[t++] = corner;
            }
            mesh.vertices = points;
            mesh.uv = uvs;
            mesh.normals = normals;
            mesh.triangles = triangles;
            mesh.bounds = new Bounds(new Vector3(size.x * 0.5f, -size.y * 0.5f, 0f), new Vector3(size.x, size.y * 1.3f, depth * 2f + 0.01f));
            if (isNew) AssetDatabase.CreateAsset(mesh, path);
            else EditorUtility.SetDirty(mesh);
            return mesh;
        }

        public static MeshRenderer Place(Transform parent, string name, Mesh mesh, Material material, Vector3 position, float yaw)
        {
            var go = new GameObject(name) { layer = parent.gameObject.layer };
            go.transform.SetParent(parent, false);
            go.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            return renderer;
        }
    }
}
