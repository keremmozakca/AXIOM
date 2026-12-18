// Builds the Acoustic Resonator prefab (Prefabs/Gadgets/AcousticResonator.prefab) in edit mode:
// a small brass tuning-fork placeholder on the Throwable layer, a Rigidbody with continuous collision
// (so a fast throw does not pass through thin walls), a sphere collider and a gold light that glows while it rings.
// BuildModel is shared with the pickups, so the pickup looks like the gadget it gives.
using Axiom.Core.Events;
using Axiom.Gadgets;
using UnityEditor;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class ResonatorPrefabBuilder
    {
        public const string PrefabPath = "Assets/_Project/Prefabs/Gadgets/AcousticResonator.prefab";
        public const string MaterialPath = "Assets/_Project/Art/Materials/M_Placeholder_Resonator.mat";

        public static GameObject Build(GadgetData data, NoiseEventChannel noiseChannel, Material material)
        {
            int layer = LayerMask.NameToLayer("Throwable");
            var root = new GameObject("AcousticResonator") { layer = layer };
            try
            {
                BuildModel(root.transform, material);

                var body = root.AddComponent<Rigidbody>();
                body.mass = 0.4f;
                body.angularDamping = 0.5f;
                body.interpolation = RigidbodyInterpolation.Interpolate;
                body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

                var collider = root.AddComponent<SphereCollider>();
                collider.radius = 0.09f;

                var lightGo = new GameObject("RingLight") { layer = layer };
                lightGo.transform.SetParent(root.transform, false);
                var ringLight = lightGo.AddComponent<Light>();
                ringLight.type = LightType.Point;
                ringLight.color = UiKit.Gold;
                ringLight.range = 4f;
                ringLight.intensity = 3f;
                ringLight.shadows = LightShadows.None;
                ringLight.enabled = false;

                var resonator = root.AddComponent<AcousticResonator>();
                EditorAssetUtils.Wire(resonator, ("data", data), ("noiseChannel", noiseChannel), ("body", body),
                    ("ownCollider", collider), ("ringLight", ringLight));

                return PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        // Placeholder until the Meshy model: a brass disc with two prongs, about 20 cm tall. No colliders.
        public static void BuildModel(Transform parent, Material material)
        {
            Part(parent, PrimitiveType.Cylinder, "Base", new Vector3(0f, -0.04f, 0f), new Vector3(0.12f, 0.025f, 0.12f), material);
            Part(parent, PrimitiveType.Cube, "ProngL", new Vector3(-0.035f, 0.04f, 0f), new Vector3(0.025f, 0.14f, 0.025f), material);
            Part(parent, PrimitiveType.Cube, "ProngR", new Vector3(0.035f, 0.04f, 0f), new Vector3(0.025f, 0.14f, 0.025f), material);
        }

        private static void Part(Transform parent, PrimitiveType type, string name, Vector3 position, Vector3 scale, Material material)
        {
            GameObject part = GameObject.CreatePrimitive(type);
            part.name = name;
            part.layer = parent.gameObject.layer;
            Object.DestroyImmediate(part.GetComponent<Collider>());
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            part.GetComponent<MeshRenderer>().sharedMaterial = material;
        }
    }
}
