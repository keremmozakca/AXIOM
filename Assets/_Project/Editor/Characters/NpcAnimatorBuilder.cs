// Animator controllers that came with R5, next to the player's and the guard's (CharacterAnimatorBuilder):
//   Civilian : Locomotion (Speed) and Crouch (cowering) as before, plus "Pose": 1 = talking, 2 = sitting. A pose plays only
//              while the NPC stands still; walking off or cowering ends it.
//   Lantern  : the guard's controller with one more layer for the right arm, which holds the lantern up while "Lantern" is
//              true. HangingLantern clears it when he falls or needs the hand for a weapon.
// They are built the first time a prefab needs them.
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using Axiom.AI.Guard;

namespace Axiom.EditorTools
{
    public static class NpcAnimatorBuilder
    {
        private const string Folder = "Assets/_Project/Art/Animations/Controllers";
        public const string CivilianControllerPath = Folder + "/AC_Civilian.controller";
        public const string LanternControllerPath = Folder + "/AC_GuardLantern.controller";
        private const string ArmMaskPath = Folder + "/AM_RightArm.mask";
        private const float StandStill = 0.12f;

        public static void EnsureCivilian()
        {
            if (AssetDatabase.LoadAssetAtPath<AnimatorController>(CivilianControllerPath) != null) return;
            AnimatorController controller = CharacterAnimatorBuilder.CreateController(CivilianControllerPath);
            controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
            controller.AddParameter("Crouch", AnimatorControllerParameterType.Bool);
            controller.AddParameter("Pose", AnimatorControllerParameterType.Int);

            AnimatorState locomotion = CharacterAnimatorBuilder.AddBlendState(controller, "Locomotion", 5.36f,
                ("Idle_Loop", 0f), ("Walk_Loop", 0.97f), ("Jog_Fwd_Loop", 5.36f));
            AnimatorState crouch = CharacterAnimatorBuilder.AddBlendState(controller, "Crouch", 0.75f, ("Crouch_Idle_Loop", 0f), ("Crouch_Fwd_Loop", 0.75f));
            AnimatorState talk = CharacterAnimatorBuilder.AddClipState(controller, "Talk", "Idle_Talking_Loop");
            AnimatorState sit = CharacterAnimatorBuilder.AddClipState(controller, "Sit", "Sitting_Idle_Loop");
            if (locomotion == null || crouch == null || talk == null || sit == null) return;
            controller.layers[0].stateMachine.defaultState = locomotion;

            CharacterAnimatorBuilder.Connect(locomotion, crouch, 0.2f, (AnimatorConditionMode.If, "Crouch"));
            CharacterAnimatorBuilder.Connect(crouch, locomotion, 0.2f, (AnimatorConditionMode.IfNot, "Crouch"));
            foreach ((AnimatorState pose, int number) in new[] { (talk, 1), (sit, 2) })
            {
                AnimatorStateTransition enter = locomotion.AddTransition(pose);
                enter.hasExitTime = false;
                enter.duration = 0.3f;
                enter.AddCondition(AnimatorConditionMode.Equals, number, "Pose");
                enter.AddCondition(AnimatorConditionMode.Less, StandStill, "Speed");
                enter.AddCondition(AnimatorConditionMode.IfNot, 0f, "Crouch");
                AnimatorStateTransition leave = pose.AddTransition(locomotion);
                leave.hasExitTime = false;
                leave.duration = 0.25f;
                leave.AddCondition(AnimatorConditionMode.Greater, StandStill * 1.5f, "Speed");
                CharacterAnimatorBuilder.Connect(pose, crouch, 0.25f, (AnimatorConditionMode.If, "Crouch"));
            }
            CharacterAnimatorBuilder.Save(controller);
        }

        public static RuntimeAnimatorController EnsureLantern(GuardProfile guard)
        {
            var existing = AssetDatabase.LoadAssetAtPath<AnimatorController>(LanternControllerPath);
            if (existing != null) return existing;
            if (!CharacterAnimatorBuilder.BuildGuard(guard, LanternControllerPath)) return null;
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(LanternControllerPath);

            var mask = new AvatarMask();
            for (int i = 0; i < (int)AvatarMaskBodyPart.LastBodyPart; i++)
                mask.SetHumanoidBodyPartActive((AvatarMaskBodyPart)i, i == (int)AvatarMaskBodyPart.RightArm || i == (int)AvatarMaskBodyPart.RightFingers);
            AssetDatabase.CreateAsset(mask, ArmMaskPath);

            controller.AddParameter(new AnimatorControllerParameter { name = "Lantern", type = AnimatorControllerParameterType.Bool, defaultBool = true });
            AnimatorStateMachine machine = WeaponLayerBuilder.AddLayer(controller, "LanternArm", mask);
            AnimatorState hold = machine.AddState("Hold");
            hold.motion = CharacterAnimationImport.LoadClip("Idle_Lantern_Loop");
            AnimatorState down = machine.AddState("Down"); // no motion: the layers below show through
            machine.defaultState = hold;
            CharacterAnimatorBuilder.Connect(hold, down, 0.1f, (AnimatorConditionMode.IfNot, "Lantern"));
            CharacterAnimatorBuilder.Connect(down, hold, 0.4f, (AnimatorConditionMode.If, "Lantern"));
            CharacterAnimatorBuilder.Save(controller);
            return controller;
        }
    }
}
