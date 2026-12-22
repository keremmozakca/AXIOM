// The weapon layers of the guard's Animator Controller (I4). The first layer keeps the legs walking; on top of it come
//   LoweredArms : only the arms, for the lowered pistol. Head and back stay with the first layer: he walks upright and looks around;
//   Weapon      : the whole upper body, for aiming, shooting and the baton.
// GuardWeapon sets their parameters:
//   Weapon   (int)   : 0 nothing, 1 pistol lowered, 2 pistol aimed, 3 baton
//   AimPitch (float) : degrees up (+) or down (-) to the player; blends the pack's three aim poses
//   Shoot, Swing     : one shot, one blow
// In "Empty" a layer has no motion, so the layers below show through (walking, folded arms, the fall).
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class WeaponLayerBuilder
    {
        private const string Folder = "Assets/_Project/Art/Animations/Controllers/";
        private static readonly AvatarMaskBodyPart[] UpperBody =
        {
            AvatarMaskBodyPart.Body, AvatarMaskBodyPart.Head, AvatarMaskBodyPart.LeftArm, AvatarMaskBodyPart.RightArm,
            AvatarMaskBodyPart.LeftFingers, AvatarMaskBodyPart.RightFingers,
        };
        private static readonly AvatarMaskBodyPart[] Arms =
            { AvatarMaskBodyPart.LeftArm, AvatarMaskBodyPart.RightArm, AvatarMaskBodyPart.LeftFingers, AvatarMaskBodyPart.RightFingers };

        public static bool Add(AnimatorController controller)
        {
            controller.AddParameter("Weapon", AnimatorControllerParameterType.Int);
            controller.AddParameter("AimPitch", AnimatorControllerParameterType.Float);
            controller.AddParameter("Shoot", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Swing", AnimatorControllerParameterType.Trigger);

            AnimatorStateMachine arms = AddLayer(controller, "LoweredArms", Mask("AM_Arms", Arms));
            AnimatorState hanging = arms.AddState("Empty"), lowered = Clip(arms, "Lowered", "Pistol_Aim_Down");
            if (lowered == null) return false;
            arms.defaultState = hanging;
            Change(hanging, lowered, AnimatorConditionMode.Equals, 1);
            Change(lowered, hanging, AnimatorConditionMode.NotEqual, 1);

            AnimatorStateMachine machine = AddLayer(controller, "Weapon", UpperBodyMask());
            AnimatorState empty = machine.AddState("Empty");
            machine.defaultState = empty;
            AnimatorState aim = Aim(controller, machine), ready = Clip(machine, "BatonReady", "Sword_Idle");
            AnimatorState shoot = Clip(machine, "Shoot", "Pistol_Shoot"), swing = Clip(machine, "Swing", "Sword_Attack");
            if (aim == null || ready == null || shoot == null || swing == null) return false;

            // Any pose can follow any other; the condition is always the number in "Weapon".
            foreach (AnimatorState from in new[] { empty, ready, swing }) Change(from, aim, AnimatorConditionMode.Equals, 2);
            foreach (AnimatorState from in new[] { empty, aim, shoot }) Change(from, ready, AnimatorConditionMode.Equals, 3);
            foreach (AnimatorState from in new[] { aim, ready, shoot, swing }) Change(from, empty, AnimatorConditionMode.Less, 2);

            // An attack plays once and returns to the pose it came from.
            CharacterAnimatorBuilder.Connect(aim, shoot, 0.03f, (AnimatorConditionMode.If, "Shoot"));
            CharacterAnimatorBuilder.Connect(ready, swing, 0.08f, (AnimatorConditionMode.If, "Swing"));
            Return(shoot, aim, 0.8f, 0.1f);
            Return(swing, ready, 0.62f, 0.25f);
            return true;
        }

        internal static AvatarMask UpperBodyMask() => Mask("AM_UpperBody", UpperBody);

        internal static AnimatorStateMachine AddLayer(AnimatorController controller, string name, AvatarMask mask)
        {
            var machine = new AnimatorStateMachine { name = name, hideFlags = HideFlags.HideInHierarchy };
            AssetDatabase.AddObjectToAsset(machine, controller);
            controller.AddLayer(new AnimatorControllerLayer
                { name = name, avatarMask = mask, defaultWeight = 1f, blendingMode = AnimatorLayerBlendingMode.Override, stateMachine = machine });
            return machine;
        }

        private static AnimatorState Aim(AnimatorController controller, AnimatorStateMachine machine)
        {
            var tree = new BlendTree
                { name = "Aim", blendType = BlendTreeType.Simple1D, blendParameter = "AimPitch", useAutomaticThresholds = false, hideFlags = HideFlags.HideInHierarchy };
            AssetDatabase.AddObjectToAsset(tree, controller);
            foreach ((string clipName, float pitch) in new[] { ("Pistol_Aim_Down", -76f), ("Pistol_Aim_Neutral", 0f), ("Pistol_Aim_Up", 98f) }) // measured on the clips
            {
                AnimationClip clip = CharacterAnimationImport.LoadClip(clipName);
                if (clip == null) return null;
                tree.AddChild(clip, pitch);
            }
            AnimatorState state = machine.AddState("Aim");
            state.motion = tree;
            return state;
        }

        internal static AnimatorState Clip(AnimatorStateMachine machine, string name, string clipName)
        {
            AnimationClip clip = CharacterAnimationImport.LoadClip(clipName);
            if (clip == null) return null;
            AnimatorState state = machine.AddState(name);
            state.motion = clip;
            return state;
        }

        private static void Change(AnimatorState from, AnimatorState to, AnimatorConditionMode mode, int weapon)
        {
            AnimatorStateTransition change = from.AddTransition(to);
            change.hasExitTime = false;
            change.duration = 0.2f;
            change.AddCondition(mode, weapon, "Weapon");
        }

        internal static void Return(AnimatorState from, AnimatorState to, float exitTime, float duration)
        {
            AnimatorStateTransition back = from.AddTransition(to);
            back.hasExitTime = true;
            back.exitTime = exitTime;
            back.duration = duration;
        }

        private static AvatarMask Mask(string name, AvatarMaskBodyPart[] parts)
        {
            string path = Folder + name + ".mask";
            var mask = AssetDatabase.LoadAssetAtPath<AvatarMask>(path);
            if (mask != null) return mask;
            mask = new AvatarMask();
            for (int i = 0; i < (int)AvatarMaskBodyPart.LastBodyPart; i++)
                mask.SetHumanoidBodyPartActive((AvatarMaskBodyPart)i, System.Array.IndexOf(parts, (AvatarMaskBodyPart)i) >= 0);
            AssetDatabase.CreateAsset(mask, path);
            return mask;
        }
    }
}
