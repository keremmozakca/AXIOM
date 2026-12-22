// What the player sees on the floor while he aims a gadget, built in edit mode as children of the Player:
//   Ring  : a GroundRing (LineRenderer circle): how far the resonator is heard, how wide the Volta trap's trigger is.
//   Ghost : a see-through copy of a prop (no collider, switched off): where the trap would go.
using Axiom.Gadgets;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Axiom.EditorTools
{
    public static class GadgetPreviewBuilder
    {
        private const string MaterialFolder = "Assets/_Project/Art/Materials/";

        public static GroundRing Ring(Transform player, string name, Color colour, float width)
        {
            Transform ring = EditorAssetUtils.FindOrCreateChild(player, name);
            var line = EditorAssetUtils.GetOrAdd<LineRenderer>(ring.gameObject);
            line.useWorldSpace = false;
            line.loop = true;
            line.alignment = LineAlignment.TransformZ; // lies flat: its Z looks up
            line.widthMultiplier = width;
            line.sharedMaterial = SeeThrough($"M_{name}", new Color(colour.r, colour.g, colour.b, 0.75f));
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.receiveShadows = false;
            line.positionCount = 0;
            line.enabled = false;
            var ground = EditorAssetUtils.GetOrAdd<GroundRing>(ring.gameObject);
            EditorAssetUtils.Wire(ground, ("line", line));
            return ground;
        }

        public static GameObject Ghost(Transform player, string name, string prop)
        {
            Transform old = player.Find(name);
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var ghost = new GameObject(name);
            ghost.transform.SetParent(player, false);
            PropKit.Place(ghost.transform, prop, Vector3.zero);
            Material material = SeeThrough("M_GadgetGhost", new Color(0.45f, 0.75f, 1f, 0.35f));
            foreach (MeshRenderer renderer in ghost.GetComponentsInChildren<MeshRenderer>())
            {
                var materials = new Material[renderer.sharedMaterials.Length];
                System.Array.Fill(materials, material);
                renderer.sharedMaterials = materials;
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = false;
            }
            ghost.SetActive(false);
            return ghost;
        }

        private static Material SeeThrough(string name, Color colour)
        {
            string path = $"{MaterialFolder}{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
                AssetDatabase.CreateAsset(material, path);
            }
            material.SetColor("_BaseColor", colour);
            material.SetFloat("_Surface", 1f); // transparent, alpha blended
            material.SetFloat("_Blend", 0f);
            material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            material.SetFloat("_ZWrite", 0f);
            material.SetFloat("_Cull", (float)CullMode.Off);
            material.SetOverrideTag("RenderType", "Transparent");
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.renderQueue = (int)RenderQueue.Transparent;
            EditorUtility.SetDirty(material);
            return material;
        }
    }
}
