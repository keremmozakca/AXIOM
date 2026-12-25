// The people and lamps of the opening film, one group per shot under "Opening/Sets" (all switched off; the Timeline switches a
// group on for its shot). The people are PosedActors: the same bodies and clothes as in the game, without AI or colliders.
// Hale, Marsh and the officer are the real ones of the meeting room, so those two groups only bring a lamp.
using System;
using System.Collections.Generic;
using Axiom.Story;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class OpeningSetBuilder
    {
        private const string ControllerPath = "Assets/_Project/Art/Animations/Controllers/AC_Opening.controller";
        private const string ArmMaskPath = "Assets/_Project/Art/Animations/Controllers/AM_RightArm.mask";
        private const float WalkClipSpeed = 0.97f; // metres per second of Walk_Loop at its own pace
        private static readonly string[] Poses = { "Idle_Loop", "Idle_FoldArms_Loop", "Idle_Talking_Loop", "Sitting_Idle_Loop", "Walk_Loop" };
        private static readonly Color Warm = new Color(1f, 0.78f, 0.52f), Cold = new Color(0.62f, 0.76f, 1f), Red = new Color(1f, 0.35f, 0.25f);

        public static Dictionary<string, GameObject> Build(Transform film)
        {
            EnsureController();
            Transform sets = new GameObject("Sets").transform;
            sets.SetParent(film, false);
            var made = new Dictionary<string, GameObject>();
            Transform Set(string name)
            {
                var set = new GameObject("Set_" + name);
                set.transform.SetParent(sets, false);
                made[name] = set;
                return set.transform;
            }

            Transform s = Set("Kessler");
            Actor(s, "Kessler", CharacterModelKit.Guard, Armed(OfficerLooks.DressKessler), At(2.85f, 0f, 122f), 163f, "Idle_FoldArms_Loop", 0.2f);
            Lamp(s, At(2.1f, 1.9f, 120.5f), Warm, 3.4f, 3.2f);
            Lamp(s, At(4.4f, 2.4f, 123.4f), Cold, 5f, 4f);

            Lamp(Set("Hale"), At(23.6f, 2.1f, -5.5f), Warm, 3.6f, 4f);
            Lamp(Set("Marsh"), At(24.5f, 2.1f, -3.1f), Warm, 3.4f, 4f);

            s = Set("Lenz");
            Actor(s, "Lenz", CharacterModelKit.Professor, FacultyLooks.DressLenz, At(23.8f, 0f, 15.9f), 270f, "Sitting_Idle_Loop", 0.1f);
            PropKit.Place(s, "PROP_Chair_Wood", At(23.8f, 0f, 15.9f), -90f);
            GameObject lens = PropKit.Place(s, "PROP_Lens", At(22.33f, 0.81f, 15.78f), -76f);
            if (lens != null) LensGlass(lens);
            Lamp(s, At(22.5f, 1.8f, 15.1f), Warm, 0.7f, 2.5f);

            s = Set("Clara");
            Actor(s, "Clara", CharacterModelKit.Girl, FacultyLooks.DressClara, At(21.3f, 0f, 24.55f), 128f, "Idle_FoldArms_Loop", 0.3f);
            Lamp(s, At(22.6f, 2.1f, 23.4f), Warm, 2.6f, 3.6f);
            Lamp(s, At(18.8f, 2.6f, 22.4f), Warm, 3f, 4.5f);
            for (int i = 0; i < 6; i++) // three pairs, in step; the first one carries a lantern
                Actor(s, "Soldier_" + i, CharacterModelKit.Guard, Armed(OfficerLooks.DressGreatcoat), At(15.6f - 1.7f * (i / 2), 0f, 22.35f + 0.95f * (i % 2)),
                    90f, "Walk_Loop", 0f, 1.3f, i == 1);

            s = Set("Lucian");
            Actor(s, "Lucian", CharacterModelKit.Student, DressLucian, At(6.75f, 0f, -3.95f), 80f, "Idle_Loop", 0.6f);
            Lamp(s, At(8f, 2f, -2.9f), Warm, 3.2f, 3f);
            Lamp(s, At(5.9f, 1.9f, -3f), Cold, 1.2f, 2f);

            s = Set("Mask");
            Lamp(s, At(5.75f, 1.75f, -3.15f), Warm, 0.4f, 1.6f);
            Lamp(s, At(5.5f, 1.05f, -2.45f), Cold, 0.35f, 1.2f);

            s = Set("Silhouette");
            Actor(s, "Axiom", CharacterModelKit.Player, a => CostumeLooks.DressAxiom(a), At(39.1f, TowerBuilder.RoofHeight, 39.75f), 36f, "Idle_Loop", 0f);

            s = Set("Reveal");
            Actor(s, "Axiom", CharacterModelKit.Player, a => CostumeLooks.DressAxiom(a), At(38.35f, TowerBuilder.RoofHeight, 43.1f), 30f, "Idle_Loop", 0.4f);
            Lamp(s, At(39.3f, 14.1f, 44.3f), Cold, 4.5f, 3f);
            Lamp(s, At(37.3f, 14.2f, 42.6f), Warm, 4f, 2.6f);
            Lamp(s, At(38.6f, 12.4f, 44.4f), Red, 0.8f, 2.4f);

            foreach (GameObject set in made.Values) set.SetActive(false);
            return made;
        }

        internal static void Actor(Transform set, string name, CharacterModelKit.CharacterLook look, Action<Animator> dress, Vector3 place, float yaw,
            string pose, float startAt, float walkSpeed = 0f, bool lantern = false)
        {
            var root = new GameObject(name);
            root.transform.SetParent(set, false);
            root.transform.SetPositionAndRotation(place, Quaternion.Euler(0f, yaw, 0f));
            var film = new CharacterModelKit.CharacterLook(look.Name, look.BodyColor, look.Height, ControllerPath, AnimatorCullingMode.AlwaysAnimate, look.Female);
            Animator model = CharacterModelKit.AddModel(root.transform, film, LayerMask.NameToLayer("Ignore Raycast"));
            if (model == null) return;
            dress(model);
            GameObject lamp = lantern ? OfficerLooks.LanternInHand(model, root.transform, out _) : null;
            foreach (Renderer r in root.GetComponentsInChildren<Renderer>(true)) r.allowOcclusionWhenDynamic = false;
            var actor = root.AddComponent<PosedActor>();
            EditorAssetUtils.Wire(actor, ("animator", model), ("lantern", lamp != null ? lamp.transform : null));
            EditorAssetUtils.SetFloat(actor, "startAt", startAt);
            EditorAssetUtils.SetFloat(actor, "walkSpeed", walkSpeed);
            EditorAssetUtils.SetFloat(actor, "animationSpeed", walkSpeed > 0f ? walkSpeed / WalkClipSpeed : 1f);
            WorldPropsBuilder.SetString(actor, "pose", pose);
        }

        // The student's clothes, with dark eyebrows like the player's (CostumeLooks.WireCostumeSwitch).
        private static void DressLucian(Animator model)
        {
            CostumeLooks.DressStudent(model, 0);
            var hair = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Art/Materials/M_STUDENT_HairA.mat");
            foreach (SkinnedMeshRenderer r in model.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                if (r.name.IndexOf("brow", StringComparison.OrdinalIgnoreCase) >= 0) r.sharedMaterial = hair;
        }

        // The prop's glass is that of a lamp; the lens only has a little of the lamplight in it.
        private static void LensGlass(GameObject lens)
        {
            Material glass = CostumeKit.Glow(CostumeKit.Lit("M_LENS_Glass", new Color(0.55f, 0.68f, 0.74f), 0f, 0.97f), new Color(1f, 0.7f, 0.35f) * 0.25f);
            foreach (Renderer r in lens.GetComponentsInChildren<Renderer>())
                r.sharedMaterials = Array.ConvertAll(r.sharedMaterials, m => m.name.Contains("LampGlass") ? glass : m);
        }

        internal static Action<Animator> Armed(Action<Animator> dress) => model =>
        {
            dress(model);
            GuardArmory.Equip(model);
        };

        // A soft lamp of the film crew: no shadows, only there during the shot.
        internal static void Lamp(Transform set, Vector3 place, Color colour, float intensity, float range)
        {
            var lamp = new GameObject("Lamp").AddComponent<Light>();
            lamp.transform.SetParent(set, false);
            lamp.transform.position = place;
            lamp.type = LightType.Point;
            lamp.color = colour;
            lamp.intensity = intensity;
            lamp.range = range;
            lamp.shadows = LightShadows.None;
        }

        // One state per pose, named after its clip: PosedActor plays the one it wants.
        internal static void EnsureController()
        {
            if (AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath) != null) return;
            AnimatorController controller = CharacterAnimatorBuilder.CreateController(ControllerPath);
            foreach (string pose in Poses) CharacterAnimatorBuilder.AddClipState(controller, pose, pose);
            AnimatorStateMachine arm = WeaponLayerBuilder.AddLayer(controller, "LanternArm", AssetDatabase.LoadAssetAtPath<AvatarMask>(ArmMaskPath));
            arm.defaultState = WeaponLayerBuilder.Clip(arm, "Hold", "Idle_Lantern_Loop"); // PosedActor sets the layer's weight
            CharacterAnimatorBuilder.Save(controller);
        }

        private static Vector3 At(float x, float y, float z) => new Vector3(x, y, z);
    }
}
