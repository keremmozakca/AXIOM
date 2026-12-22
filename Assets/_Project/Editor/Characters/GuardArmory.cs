// The Concordat's weapons (I4): revolver, baton, holster and baton loop (Tools/blender/build_guard_weapons.py).
//   Equip : hangs holster, revolver and baton on the belt, on top of whatever he wears (tunic or greatcoat). The distance from
//           the body is measured on the clothes, so the holster lies on the cloth and follows the slope of the coat.
//   Arm   : Equip, plus the copies in the right hand and the GuardWeapon component that shows one or the other.
// The grip comes from the hand's own bones: the angles were measured on the clip Pistol_Aim_Neutral, where the barrel points
// straight ahead. Everything is a child of a bone (pelvis or hand), so it moves with the body.
using Axiom.AI.Guard;
using Axiom.Core.Events;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class GuardArmory
    {
        public const string ShotChannelPath = "Assets/_Project/Data/Events/ShotChannel.asset";
        private const float BeltHeight = 1.0f;     // metres above his feet
        private const float ReferencePalm = 0.122f; // wrist to knuckle on the clips' skeleton
        private static readonly Vector3 BarrelEnd = new Vector3(0f, 0.062f, 0.2f); // on PROP_Revolver

        public struct Belt
        {
            public GameObject Pistol, Baton;
        }

        public static Belt Equip(Animator model)
        {
            Transform hip = OnBelt(model, "Holster", 105f);
            PropKit.Place(hip, "PROP_Holster", Vector3.zero);
            // Barrel down in the pouch, butt to the back.
            Transform pistol = Child(hip, "Revolver_Holstered", new Vector3(0f, -0.015f, 0.031f), Quaternion.LookRotation(Vector3.down, Vector3.left));
            pistol.localPosition += Vector3.right * 0.062f; // the barrel, not the grip, is in the middle of the pouch
            PropKit.Place(pistol, "PROP_Revolver", Vector3.zero);

            Transform loop = OnBelt(model, "BatonLoop", -115f);
            PropKit.Place(loop, "PROP_BatonFrog", Vector3.zero);
            Transform baton = Child(loop, "Baton_OnBelt", new Vector3(0f, 0.002f, 0.031f), Quaternion.LookRotation(Vector3.forward, Vector3.down));
            PropKit.Place(baton, "PROP_Baton", Vector3.zero);
            return new Belt { Pistol = pistol.gameObject, Baton = baton.gameObject };
        }

        public static GuardWeapon Arm(Animator model, GuardBrain brain, bool carriesLantern)
        {
            Belt belt = Equip(model);
            Transform root = model.transform;
            Transform hand = Bone(root, "hand_r");
            Vector3 grip = Grip(root, out Vector3 along, out Vector3 up, out Vector3 palm);

            Transform pistol = Holder(hand, "Revolver_InHand", grip, Quaternion.LookRotation(along * 0.974f - up * 0.226f, along * 0.227f + up * 0.973f));
            PropKit.Place(pistol, "PROP_Revolver", Vector3.zero);
            Transform muzzle = Child(pistol, "Muzzle", BarrelEnd, Quaternion.identity);
            Vector3 shaft = (up * 0.94f + along * 0.34f).normalized; // leans a little over the knuckles
            Transform baton = Holder(hand, "Baton_InHand", grip, Quaternion.LookRotation(Vector3.Cross(shaft, palm), shaft));
            PropKit.Place(baton, "PROP_Baton", Vector3.zero);
            pistol.gameObject.SetActive(false);
            baton.gameObject.SetActive(false);

            var weapon = brain.gameObject.AddComponent<GuardWeapon>();
            EditorAssetUtils.Wire(weapon, ("brain", brain), ("animator", model), ("shotChannel", EditorAssetUtils.LoadOrCreate<ShotEventChannel>(ShotChannelPath)),
                ("pistolInHand", pistol.gameObject), ("pistolInHolster", belt.Pistol), ("batonInHand", baton.gameObject), ("batonOnBelt", belt.Baton),
                ("muzzle", muzzle));
            EditorAssetUtils.SetInt(weapon, "surfaces", LayerMask.GetMask("Environment", "VisionBlocker"));
            var so = new UnityEditor.SerializedObject(weapon);
            so.FindProperty("carriesLantern").boolValue = carriesLantern;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorAssetUtils.Wire(brain, ("weapon", weapon));
            return weapon;
        }

        // Something upright in the closed right hand (the player's resonator): its Y comes out above the thumb.
        public static Transform InRightHand(Animator model, string name, float aboveGrip)
        {
            Vector3 grip = Grip(model.transform, out Vector3 along, out Vector3 up, out Vector3 palm);
            Transform hand = Bone(model.transform, "hand_r");
            Transform old = hand.Find(name);
            if (old != null) Object.DestroyImmediate(old.gameObject);
            return Holder(hand, name, grip + up * aboveGrip, Quaternion.LookRotation(Vector3.Cross(up, palm), up));
        }

        // The middle of the closed right hand. along: wrist to fingers, up: little finger to index, palm: where the palm looks.
        private static Vector3 Grip(Transform root, out Vector3 along, out Vector3 up, out Vector3 palm)
        {
            Vector3 wrist = Bone(root, "hand_r").position;
            along = Bone(root, "middle_01_r").position - wrist;
            float scale = along.magnitude / ReferencePalm;
            along.Normalize();
            up = Vector3.ProjectOnPlane(Bone(root, "index_01_r").position - Bone(root, "pinky_01_r").position, along).normalized;
            Vector3 thumb = Bone(root, "thumb_02_r").position - wrist;
            palm = Vector3.ProjectOnPlane(Vector3.ProjectOnPlane(thumb, along), up).normalized;
            return wrist + (along * 0.1f + palm * 0.036f) * scale;
        }

        // A holder on the belt, on the outside of the clothes. angle: 0 = in front of him, 90 = his right side.
        // Its Z points away from the body, its Y up along the cloth.
        public static Transform OnBelt(Animator model, string name, float angle)
        {
            Transform root = model.transform;
            // The model's own forward axis points backwards, so his front is taken from his arms.
            Vector3 front = Vector3.Cross(Bone(root, "hand_r").position - Bone(root, "hand_l").position, root.up).normalized;
            Vector3 outward = Quaternion.AngleAxis(angle, root.up) * front;
            float atBelt = ClothRadius(root, outward, BeltHeight), below = ClothRadius(root, outward, BeltHeight - 0.2f);
            Vector3 up = (root.up * 0.2f - outward * Mathf.Max(0f, below - atBelt)).normalized;
            Vector3 point = root.position + root.up * BeltHeight + outward * (atBelt + 0.004f);
            return Holder(Bone(root, "pelvis"), name, point, Quaternion.LookRotation(Vector3.ProjectOnPlane(outward, up), up));
        }

        // How far the clothes reach from his axis in this direction, at this height (arms are stretched out in the rest pose).
        private static float ClothRadius(Transform root, Vector3 outward, float height)
        {
            float radius = 0.12f;
            foreach (SkinnedMeshRenderer piece in root.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if (!piece.enabled || piece.sharedMesh == null) continue;
                foreach (Vector3 vertex in piece.sharedMesh.vertices)
                {
                    Vector3 p = piece.transform.TransformPoint(vertex) - root.position;
                    if (Mathf.Abs(Vector3.Dot(p, root.up) - height) > 0.035f) continue;
                    Vector3 flat = Vector3.ProjectOnPlane(p, root.up);
                    if (Vector3.Angle(flat, outward) < 12f) radius = Mathf.Max(radius, flat.magnitude);
                }
            }
            return radius;
        }

        private static Transform Holder(Transform bone, string name, Vector3 position, Quaternion rotation)
        {
            var holder = new GameObject(name) { layer = bone.gameObject.layer }.transform;
            holder.SetParent(bone, false);
            holder.SetPositionAndRotation(position, rotation);
            Vector3 size = bone.lossyScale;
            holder.localScale = new Vector3(1f / size.x, 1f / size.y, 1f / size.z);
            return holder;
        }

        private static Transform Child(Transform parent, string name, Vector3 position, Quaternion rotation)
        {
            var child = new GameObject(name) { layer = parent.gameObject.layer }.transform;
            child.SetParent(parent, false);
            child.SetLocalPositionAndRotation(position, rotation);
            return child;
        }

        private static Transform Bone(Transform root, string name)
        {
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true)) if (t.name == name) return t;
            throw new System.InvalidOperationException($"[AXIOM] Bone '{name}' not found on {root.name}.");
        }
    }
}
