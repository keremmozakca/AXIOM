// Puts furniture props into the rooms (used by RoomFurnitureBuilder and CorridorFurnitureBuilder):
//   Stand       : on the floor at a point, its front turned by yaw (0 = towards +Z, 90 = +X, 180 = -Z, -90 = -X)
//   AgainstWall : on the floor with its back to the wall a ray from `from` along `direction` hits
//   Flat        : lying on the floor without a collider (carpets, papers)
// Every standing piece is a box collider on the Environment layer (cover, blocks sight, "not walkable" for the
// NavMesh) with the prop model as a child, so the look and the collision are separate. Flat wall pieces (portraits,
// maps, boards) go through PropKit.OnWall. The walls must be built first.
using System;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class Furnish
    {
        private const int NotWalkableArea = 1;

        public static Transform Group(Transform geo, string name)
        {
            Transform group = GreyboxKit.Group(geo, name);
            MarkStatic(group.gameObject); // props placed straight under the group copy its layer and flags
            return group;
        }

        // fit: scale the footprint to `size` (props made for other sizes, e.g. the Library's bookshelves).
        public static GameObject Stand(Transform group, string prop, Vector3 size, Vector3 floor, float yaw, bool fit = false)
        {
            var box = new GameObject(FormattableString.Invariant($"{prop.Replace("PROP_", "")}_{floor.x:0.0}_{floor.z:0.0}"));
            box.transform.SetParent(group, false);
            box.transform.SetLocalPositionAndRotation(floor + Vector3.up * (size.y * 0.5f), Quaternion.Euler(0f, yaw, 0f));
            MarkStatic(box);
            box.AddComponent<BoxCollider>().size = size;
            var modifier = box.AddComponent<NavMeshModifier>();
            modifier.overrideArea = true;
            modifier.area = NotWalkableArea;
            GameObject model = fit ? PropKit.Dress(box, prop) : PropKit.Place(box.transform, prop, Vector3.down * (size.y * 0.5f));
            if (model == null) Debug.LogWarning($"[AXIOM] Prop {prop} is missing: run Tools/blender/build_interior_props.py.");
            return box;
        }

        // `from` is a point in the room (its y = the height of the ray: below the windows for radiators).
        public static GameObject AgainstWall(Transform group, string prop, Vector3 size, Vector3 from, Vector3 direction, bool fit = false)
        {
            Physics.SyncTransforms();
            if (!Physics.Raycast(from, direction, out RaycastHit hit, 20f, LayerMask.GetMask("Environment")))
            {
                Debug.LogWarning($"[AXIOM] No wall found for {prop} from {from}.");
                return null;
            }
            Vector3 floor = hit.point - direction * (size.z * 0.5f + 0.03f);
            floor.y = 0f;
            return Stand(group, prop, size, floor, Quaternion.LookRotation(-direction).eulerAngles.y, fit);
        }

        public static GameObject Flat(Transform group, string prop, Vector3 floor, float yaw) =>
            PropKit.Place(group, prop, floor + Vector3.up * 0.01f, yaw);

        private static void MarkStatic(GameObject go)
        {
            go.layer = LayerMask.NameToLayer("Environment");
            GameObjectUtility.SetStaticEditorFlags(go, StaticEditorFlags.OccludeeStatic | StaticEditorFlags.BatchingStatic |
                StaticEditorFlags.ReflectionProbeStatic);
        }
    }
}
