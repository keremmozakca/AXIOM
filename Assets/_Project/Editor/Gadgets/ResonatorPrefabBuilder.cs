// Builds the Acoustic Resonator prefab (Prefabs/Gadgets/AcousticResonator.prefab) in edit mode:
// the brass tuning fork on the Throwable layer, a Rigidbody with continuous collision
// (so a fast throw does not pass through thin walls), a sphere collider and a gold light that glows while it rings.
// BuildModel is shared with the pickups, and the one in the player's hand, so they all look the same.
using Axiom.Core.Events;
using Axiom.Gadgets;
using UnityEditor;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class ResonatorPrefabBuilder
    {
        public const string PrefabPath = "Assets/_Project/Prefabs/Gadgets/AcousticResonator.prefab";

        public static GameObject Build(GadgetData data, NoiseEventChannel noiseChannel)
        {
            int layer = LayerMask.NameToLayer("Throwable");
            var root = new GameObject("AcousticResonator") { layer = layer };
            try
            {
                BuildModel(root.transform);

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

        // PROP_Resonator (Tools/blender/build_gadgets.py): a brass tuning fork, 27 cm. No colliders.
        public static GameObject BuildModel(Transform parent) => PropKit.Place(parent, "PROP_Resonator", Vector3.zero);
    }
}
