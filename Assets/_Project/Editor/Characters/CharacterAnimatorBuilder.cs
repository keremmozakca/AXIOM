// Builds the Animator Controllers in edit mode (Art/Animations/Controllers):
//   AC_Player: Locomotion (1D blend on Speed: idle / walk / jog / sprint) <-> Crouch (crouch idle / crouch walk),
//              JumpStart -> Airborne -> back to the ground, Takedown (a hook punch, then back to Locomotion).
//              Parameters: Speed, Crouch, Grounded, Jump, Takedown. Gadgets are a second layer (GadgetLayerBuilder), pulling a
//              body is one more state (DragStateBuilder).
//   AC_Guard:  Locomotion (idle / walk / jog), FoldedArms at a post, KnockedOut from any state (falls and stays down).
//              Parameters: Speed, KnockedOut, Recover, Pose. Weapons are a second layer (WeaponLayerBuilder).
// Blend thresholds are the clips' own root speeds in m/s, measured once from the root-motion versions of the
// Quaternius clips (distance / duration). So when PlayerAnimator or NavAgentAnimator sends the real speed,
// the blend tree picks the mix of clips whose feet move at that speed, and the feet do not slide.
// If the game can move faster than the fastest clip, that clip is played faster (timeScale) instead.
// Running this again deletes and rebuilds both controllers; the setup tool then re-assigns them.
using Axiom.AI.Guard;
using Axiom.Player;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class CharacterAnimatorBuilder
    {
        public const string PlayerControllerPath = "Assets/_Project/Art/Animations/Controllers/AC_Player.controller";
        public const string GuardControllerPath = "Assets/_Project/Art/Animations/Controllers/AC_Guard.controller";

        // Natural root speed of each clip (m/s), measured from UAL1_Standard_RM.
        private const float WalkClipSpeed = 0.97f;
        private const float JogClipSpeed = 5.36f;
        private const float SprintClipSpeed = 8.25f;
        internal const float CrouchWalkClipSpeed = 0.75f;

        public static bool BuildAll(PlayerMovementSettings movement, GuardProfile guard)
        {
            if (!AssetDatabase.IsValidFolder("Assets/_Project/Art/Animations/Controllers"))
                AssetDatabase.CreateFolder("Assets/_Project/Art/Animations", "Controllers");
            AssetDatabase.DeleteAsset(NpcAnimatorBuilder.LanternControllerPath); // a copy of the guard's: built again with its prefab
            AssetDatabase.DeleteAsset(NpcAnimatorBuilder.CivilianControllerPath); // built again with the first civilian prefab (step 17)
            return BuildPlayer(movement) && BuildGuard(guard, GuardControllerPath);
        }

        private static bool BuildPlayer(PlayerMovementSettings movement)
        {
            AnimatorController controller = CreateController(PlayerControllerPath);
            controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
            controller.AddParameter("Crouch", AnimatorControllerParameterType.Bool);
            controller.AddParameter(new AnimatorControllerParameter
                { name = "Grounded", type = AnimatorControllerParameterType.Bool, defaultBool = true });
            controller.AddParameter("Jump", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Takedown", AnimatorControllerParameterType.Trigger);

            AnimatorState locomotion = AddBlendState(controller, "Locomotion", movement.sprintSpeed,
                ("Idle_Loop", 0f), ("Walk_Loop", WalkClipSpeed), ("Jog_Fwd_Loop", JogClipSpeed), ("Sprint_Loop", SprintClipSpeed));
            AnimatorState crouch = AddBlendState(controller, "Crouch", movement.crouchSpeed,
                ("Crouch_Idle_Loop", 0f), ("Crouch_Fwd_Loop", CrouchWalkClipSpeed));
            AnimatorState jumpStart = AddClipState(controller, "JumpStart", "Jump_Start");
            AnimatorState airborne = AddClipState(controller, "Airborne", "Jump_Loop");
            AnimatorState takedown = AddClipState(controller, "Takedown", "Melee_Hook");
            if (locomotion == null || crouch == null || jumpStart == null || airborne == null || takedown == null) return false;
            takedown.speed = 0.8f; // the fist arrives at 0.27 s of the clip: 0.34 s in the game (PlayerTakedown.hitDelay)
            controller.layers[0].stateMachine.defaultState = locomotion;

            // Every transition is one line: from, to, blend seconds, conditions.
            Connect(locomotion, crouch, 0.2f, (AnimatorConditionMode.If, "Crouch"));
            Connect(crouch, locomotion, 0.2f, (AnimatorConditionMode.IfNot, "Crouch"));
            Connect(locomotion, jumpStart, 0.05f, (AnimatorConditionMode.If, "Jump"));
            Connect(locomotion, airborne, 0.15f, (AnimatorConditionMode.IfNot, "Grounded")); // walked off a ledge
            Connect(crouch, airborne, 0.15f, (AnimatorConditionMode.IfNot, "Grounded"));
            Connect(airborne, locomotion, 0.1f, (AnimatorConditionMode.If, "Grounded"), (AnimatorConditionMode.IfNot, "Crouch"));
            Connect(airborne, crouch, 0.1f, (AnimatorConditionMode.If, "Grounded"), (AnimatorConditionMode.If, "Crouch"));
            Connect(locomotion, takedown, 0.1f, (AnimatorConditionMode.If, "Takedown"));
            Connect(crouch, takedown, 0.1f, (AnimatorConditionMode.If, "Takedown"));

            // JumpStart plays its take-off, then hands over to the in-air loop.
            AnimatorStateTransition takeOff = jumpStart.AddTransition(airborne);
            takeOff.hasExitTime = true;
            takeOff.exitTime = 0.6f;
            takeOff.duration = 0.15f;

            // The takedown punch plays once, then the player is back on their feet (Crouch takes over if held).
            AnimatorStateTransition recover = takedown.AddTransition(locomotion);
            recover.hasExitTime = true;
            recover.exitTime = 0.85f;
            recover.duration = 0.2f;

            if (!GadgetLayerBuilder.Add(controller) || !DragStateBuilder.Add(controller, movement.dragSpeed)) return false;
            Save(controller);
            return true;
        }

        internal static bool BuildGuard(GuardProfile guard, string path)
        {
            AnimatorController controller = CreateController(path);
            controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
            controller.AddParameter("KnockedOut", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Recover", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Pose", AnimatorControllerParameterType.Int);

            AnimatorState locomotion = AddBlendState(controller, "Locomotion", guard.runSpeed,
                ("Idle_Loop", 0f), ("Walk_Loop", WalkClipSpeed), ("Jog_Fwd_Loop", JogClipSpeed));
            AnimatorState knockedOut = AddClipState(controller, "KnockedOut", "Death01");
            if (locomotion == null || knockedOut == null) return false;
            controller.layers[0].stateMachine.defaultState = locomotion;

            // At his post he folds his arms for a while (GuardIdlePose sets Pose); a step or a cleared Pose ends it.
            AnimatorState folded = AddClipState(controller, "FoldedArms", "Idle_FoldArms_Loop");
            if (folded == null) return false;
            AnimatorStateTransition fold = locomotion.AddTransition(folded);
            fold.hasExitTime = false;
            fold.duration = 0.5f;
            fold.AddCondition(AnimatorConditionMode.Equals, 1f, "Pose");
            fold.AddCondition(AnimatorConditionMode.Less, 0.12f, "Speed");
            foreach ((AnimatorConditionMode mode, float value, string parameter) in new[]
                     { (AnimatorConditionMode.NotEqual, 1f, "Pose"), (AnimatorConditionMode.Greater, 0.2f, "Speed") })
            {
                AnimatorStateTransition unfold = folded.AddTransition(locomotion);
                unfold.hasExitTime = false;
                unfold.duration = 0.35f;
                unfold.AddCondition(mode, value, parameter);
            }

            // From any state, once. The clip does not loop and the state has no way out, so the guard stays down.
            AnimatorStateTransition fall = controller.layers[0].stateMachine.AddAnyStateTransition(knockedOut);
            fall.canTransitionToSelf = false;
            fall.hasExitTime = false;
            fall.duration = 0.1f;
            fall.AddCondition(AnimatorConditionMode.If, 0f, "KnockedOut");
            // A stunned guard (Volta trap) gets up again; a knocked-out one never gets Recover.
            Connect(knockedOut, locomotion, 0.4f, (AnimatorConditionMode.If, "Recover"));
            if (!WeaponLayerBuilder.Add(controller)) return false;

            Save(controller);
            return true;
        }

        internal static AnimatorController CreateController(string path)
        {
            if (AssetDatabase.LoadAssetAtPath<AnimatorController>(path) != null) AssetDatabase.DeleteAsset(path);
            return AnimatorController.CreateAnimatorControllerAtPath(path);
        }

        internal static AnimatorState AddBlendState(AnimatorController controller, string name, float maxGameplaySpeed,
            params (string clip, float speed)[] motions)
        {
            AnimatorState state = controller.CreateBlendTreeInController(name, out BlendTree tree, 0);
            tree.blendType = BlendTreeType.Simple1D;
            tree.blendParameter = "Speed";
            tree.useAutomaticThresholds = false;
            foreach ((string clipName, float speed) in motions)
            {
                AnimationClip clip = CharacterAnimationImport.LoadClip(clipName);
                if (clip == null) return null;
                tree.AddChild(clip, speed);
            }

            // The game moves faster than the fastest clip: speed that clip up so the feet keep up.
            ChildMotion[] children = tree.children;
            int last = children.Length - 1;
            if (maxGameplaySpeed > children[last].threshold)
            {
                children[last].timeScale = maxGameplaySpeed / children[last].threshold;
                children[last].threshold = maxGameplaySpeed;
                tree.children = children;
            }
            return state;
        }

        internal static AnimatorState AddClipState(AnimatorController controller, string name, string clipName)
        {
            AnimationClip clip = CharacterAnimationImport.LoadClip(clipName);
            if (clip == null) return null;
            AnimatorState state = controller.layers[0].stateMachine.AddState(name);
            state.motion = clip;
            return state;
        }

        internal static void Connect(AnimatorState from, AnimatorState to, float duration,
            params (AnimatorConditionMode mode, string parameter)[] conditions)
        {
            AnimatorStateTransition transition = from.AddTransition(to);
            transition.hasExitTime = false;
            transition.duration = duration;
            foreach ((AnimatorConditionMode mode, string parameter) in conditions)
                transition.AddCondition(mode, 0f, parameter);
        }

        internal static void Save(AnimatorController controller)
        {
            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssets();
        }
    }
}
