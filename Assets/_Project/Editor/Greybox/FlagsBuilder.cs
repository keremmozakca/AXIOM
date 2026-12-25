// Two flagpoles side by side at the north end of the Courtyard, right of the Library gate (INNOVATION_PLAN I10). The
// Concordat's flag is bigger and hangs higher than the Academy's: the occupation at a glance. The poles are Blender props on a
// stone step (collider, not walkable), on a slant, so that neither flag hides the other from the west gate or the fountain.
// The cloths are waving sheets with the shader AXIOM/Flag. The wind blows to the south-east, so both flags show their front to
// a player who comes from the west gate or from the fountain.
using UnityEditor;
using UnityEngine;
using static Axiom.EditorTools.KitPlacer;

namespace Axiom.EditorTools
{
    public static class FlagsBuilder
    {
        public static readonly Vector3 Concordat = new Vector3(7.4f, 0f, 53.7f), Academy = new Vector3(10.3f, 0f, 51.5f);
        private const float WindYaw = 45f; // the cloth's +X (away from the pole) points to the south-east

        public static void Build(Transform group)
        {
            Flag(group, "Concordat", Concordat, 8.6f, new Vector2(3.3f, 2.2f));
            Flag(group, "Academy", Academy, 7.2f, new Vector2(2.7f, 1.8f));
        }

        private static void Flag(Transform group, string name, Vector3 foot, float poleHeight, Vector2 size)
        {
            GameObject step = Box(group, "Flag_" + name, foot + Vector3.up * 0.24f, new Vector3(0.8f, 0.48f, 0.8f), "Stone");
            if (PropKit.Dress(step, "PROP_Flagpole_" + name) == null) return;
            Cloth(step.transform, name, foot + Vector3.up * (poleHeight - 0.3f), size, WindYaw);
        }

        // corner: on the pole, at the upper edge. yaw: the cloth's +X blows away from the pole, its front looks to -Z. Also for the closing film.
        internal static void Cloth(Transform parent, string name, Vector3 corner, Vector2 size, float yaw)
        {
            Mesh cloth = SheetMesh.Make("Flag_Cloth_" + name, size, new Rect(0f, 0f, 1f, 1f), 28, 10, 0.4f);
            Vector3 away = Quaternion.Euler(0f, yaw, 0f) * Vector3.right;
            // Not static: static batching would melt it into other meshes, and the shader needs its own space for the waves.
            MeshRenderer flag = SheetMesh.Place(parent, "Cloth", cloth, Material(name), corner + away * 0.05f, yaw);
            flag.allowOcclusionWhenDynamic = false; // otherwise it disappears when seen from the west gate
        }

        private static Material Material(string name)
        {
            string path = $"Assets/_Project/Art/Materials/Props/M_Flag_{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(Shader.Find("AXIOM/Flag"));
                AssetDatabase.CreateAsset(material, path);
            }
            material.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>($"{PropTextureImport.Folder}flag_{name.ToLowerInvariant()}.png"));
            EditorUtility.SetDirty(material);
            return material;
        }
    }
}
