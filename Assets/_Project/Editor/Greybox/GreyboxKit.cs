// Shared building blocks for the edit-mode grey-box tools: palette materials (colours from the GDD),
// static boxes on the Environment layer, ramps, groups and gameplay markers (empty objects with a coloured
// Scene-view label, used later for spawn points, patrol waypoints, pickups and checkpoints).
// Positions are LOCAL to the given parent, so a whole zone can be moved by moving its root.
using Unity.AI.Navigation;
using UnityEditor;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class GreyboxKit
    {
        private const string MaterialFolder = "Assets/_Project/Art/Materials/";

        public static Material Stone { get; private set; }
        public static Material Dark { get; private set; }
        public static Material Wood { get; private set; }
        public static Material Concordat { get; private set; }
        public static Material Hedge { get; private set; }
        public static Material Board { get; private set; }

        private static int environmentLayer;
        private const int NotWalkableArea = 1; // built-in NavMesh area "Not Walkable"

        public enum MarkerColor { Gray = 0, Blue = 1, Teal = 2, Green = 3, Yellow = 4, Orange = 5, Red = 6, Purple = 7 }

        public static void Init()
        {
            Stone = EditorAssetUtils.LoadOrCreateLitMaterial(MaterialFolder + "M_Greybox_Stone.mat", new Color32(0x8C, 0x82, 0x73, 0xFF));
            Dark = EditorAssetUtils.LoadOrCreateLitMaterial(MaterialFolder + "M_Greybox_Dark.mat", new Color32(0x5E, 0x56, 0x4B, 0xFF));
            Wood = EditorAssetUtils.LoadOrCreateLitMaterial(MaterialFolder + "M_Greybox_Wood.mat", new Color32(0x6B, 0x3F, 0x2A, 0xFF));
            Concordat = EditorAssetUtils.LoadOrCreateLitMaterial(MaterialFolder + "M_Greybox_Concordat.mat", new Color32(0x5A, 0x60, 0x68, 0xFF));
            Hedge = EditorAssetUtils.LoadOrCreateLitMaterial(MaterialFolder + "M_Greybox_Hedge.mat", new Color32(0x3F, 0x4A, 0x35, 0xFF));
            Board = EditorAssetUtils.LoadOrCreateLitMaterial(MaterialFolder + "M_Greybox_Board.mat", new Color32(0x24, 0x30, 0x2A, 0xFF));
            environmentLayer = LayerMask.NameToLayer("Environment");
        }

        public static Transform Group(Transform parent, string name)
        {
            return EditorAssetUtils.FindOrCreateChild(parent, name);
        }

        // walkable = false (walls, roofs, props) marks the top of the block "Not Walkable" for the NavMesh,
        // so NPCs never get a destination on a roof or a hedge. Only floors, tiers and ramps are walkable.
        public static GameObject Block(Transform parent, string name, Vector3 localPosition, Vector3 size,
            Material material, Quaternion? localRotation = null, bool walkable = false)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.layer = environmentLayer;
            go.isStatic = true;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            go.transform.localRotation = localRotation ?? Quaternion.identity;
            go.transform.localScale = size;
            go.GetComponent<MeshRenderer>().sharedMaterial = material;

            if (!walkable)
            {
                var modifier = go.AddComponent<NavMeshModifier>();
                modifier.overrideArea = true;
                modifier.area = NotWalkableArea;
            }
            return go;
        }

        public static GameObject Floor(Transform parent, string name, Vector3 localPosition, Vector3 size, Material material)
        {
            return Block(parent, name, localPosition, size, material, null, walkable: true);
        }

        // Invisible collider (e.g. window glass). On "Ignore Raycast": blocks the player, but guards can see
        // through it and the camera does not bump into it.
        public static GameObject InvisibleBlock(Transform parent, string name, Vector3 localPosition, Vector3 size)
        {
            GameObject go = Block(parent, name, localPosition, size, Stone);
            go.layer = LayerMask.NameToLayer("Ignore Raycast");
            go.GetComponent<MeshRenderer>().enabled = false;
            return go;
        }

        // A slab whose top surface starts at bottomEdge (local) and rises along +Z by `angle` degrees.
        public static GameObject Ramp(Transform parent, string name, Vector3 bottomEdge, float angle, float length,
            float width, Material material, float thickness = 0.5f)
        {
            Quaternion rotation = Quaternion.Euler(-angle, 0f, 0f);
            Vector3 topCenter = bottomEdge + rotation * Vector3.forward * (length * 0.5f);
            Vector3 center = topCenter - rotation * Vector3.up * (thickness * 0.5f);
            return Block(parent, name, center, new Vector3(width, thickness, length), material, rotation, walkable: true);
        }

        // Empty object that marks a gameplay position. Yaw is the facing direction in degrees.
        public static Transform Marker(Transform parent, string name, Vector3 localPosition, float yaw, MarkerColor color)
        {
            Transform marker = EditorAssetUtils.FindOrCreateChild(parent, name);
            marker.localPosition = localPosition;
            marker.localRotation = Quaternion.Euler(0f, yaw, 0f);
            var icon = EditorGUIUtility.IconContent("sv_label_" + (int)color).image as Texture2D;
            if (icon != null) EditorGUIUtility.SetIconForObject(marker.gameObject, icon);
            return marker;
        }
    }
}
