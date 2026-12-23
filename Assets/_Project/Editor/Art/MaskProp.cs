// AXIOM's mask as a thing on its own: the mask and its ∴ from the costume, joined into one mesh with two materials
// (Art/Models/Generated/AXIOM_MaskProp), its middle at the origin, its face along +Z. It hangs on the cloak in the wardrobe.
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class MaskProp
    {
        private const string MeshPath = "Assets/_Project/Art/Models/Generated/AXIOM_MaskProp.asset", Materials = "Assets/_Project/Art/Materials/";

        public static GameObject Place(Transform parent, Vector3 position, Quaternion rotation)
        {
            var costume = AssetDatabase.LoadAssetAtPath<GameObject>(CostumeLooks.AxiomCostumePath);
            var pieces = new[] { "AXIOM_Mask", "AXIOM_MaskMark" }.Select(n => costume.GetComponentsInChildren<SkinnedMeshRenderer>(true)
                .First(r => r.sharedMesh.name == n || r.name == n)).ToArray();
            // The costume faces -Z, like every model that comes from Blender.
            Matrix4x4 turn = Matrix4x4.Rotate(Quaternion.Euler(0f, 180f, 0f));
            var parts = pieces.Select(p => new CombineInstance { mesh = p.sharedMesh, transform = turn * p.transform.localToWorldMatrix }).ToArray();
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(MeshPath);
            bool isNew = mesh == null;
            if (isNew) mesh = new Mesh();
            mesh.Clear();
            mesh.CombineMeshes(parts, false, true);
            mesh.RecalculateBounds();
            Vector3 middle = mesh.bounds.center;
            mesh.vertices = mesh.vertices.Select(v => v - middle).ToArray();
            mesh.boneWeights = null;
            mesh.bindposes = null;
            mesh.RecalculateBounds();
            if (isNew) AssetDatabase.CreateAsset(mesh, MeshPath);
            else EditorUtility.SetDirty(mesh);

            var go = new GameObject("AXIOM_Mask") { layer = parent.gameObject.layer };
            go.transform.SetPositionAndRotation(position, rotation);
            go.transform.SetParent(parent, true);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterials = new[] { "M_AXIOM_Porcelain", "M_AXIOM_Gold" }
                .Select(m => AssetDatabase.LoadAssetAtPath<Material>($"{Materials}{m}.mat")).ToArray();
            return go;
        }
    }
}
