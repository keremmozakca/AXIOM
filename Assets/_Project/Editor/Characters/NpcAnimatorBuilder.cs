// Animator controllers that came with R5, next to the player's and the guard's (CharacterAnimatorBuilder):
//   Civilian : Locomotion (Speed) and Crouch (cowering) as before, plus "Pose": 1 = talking (only while he stands still),
//              2 = sitting, with the clips for sitting down and getting up. A second layer, only the right arm: "Point" shows a
//              guard where the danger is (I6).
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
            controller.AddParameter("Point", AnimatorControllerParameterType.Bool);

            AnimatorState locomotion = CharacterAnimatorBuilder.AddBlendState(controller, "Locomotion", 5.36f,
                ("Idle_Loop", 0f), ("Walk_Loop", 0.97f), ("Jog_Fwd_Loop", 5.36f));
            AnimatorState crouch = CharacterAnimatorBuilder.AddBlendState(controller, "Crouch", 0.75f, ("Crouch_Idle_Loop", 0f), ("Crouch_Fwd_Loop", 0.75f));
            AnimatorState talk = CharacterAnimatorBuilder.AddClipState(controller, "Talk", "Idle_Talking_Loop");
            AnimatorState sit = CharacterAnimatorBuilder.AddClipState(controller, "Sit", "Sitting_Idle_Loop");
            AnimatorState sitDown = CharacterAnimatorBuilder.AddClipState(controller, "SitDown", "Sitting_Enter");
            AnimatorState getUp = CharacterAnimatorBuilder.AddClipState(controller, "GetUp", "Sitting_Exit");
            if (locomotion == null || crouch == null || talk == null || sit == null || sitDown == null || getUp == null) return;
            controller.layers[0].stateMachine.defaultState = locomotion;

            CharacterAnimatorBuilder.Connect(locomotion, crouch, 0.2f, (AnimatorConditionMode.If, "Crouch"));
            CharacterAnimatorBuilder.Connect(crouch, locomotion, 0.2f, (AnimatorConditionMode.IfNot, "Crouch"));
            foreach ((AnimatorState pose, int number) in new[] { (talk, 1), (sitDown, 2) })
            {
                AnimatorStateTransition enter = locomotion.AddTransition(pose);
                enter.hasExitTime = false;
                enter.duration = 0.3f;
                enter.AddCondition(AnimatorConditionMode.Equals, number, "Pose");
                enter.AddCondition(AnimatorConditionMode.Less, StandStill, "Speed");
                enter.AddCondition(AnimatorConditionMode.IfNot, 0f, "Crouch");
            }
            Leave(talk, locomotion, 0.25f, AnimatorConditionMode.Greater, StandStill * 1.5f, "Speed");
            Leave(talk, locomotion, 0.25f, AnimatorConditionMode.NotEqual, 1f, "Pose");
            WeaponLayerBuilder.Return(sitDown, sit, 0.9f, 0.1f);
            Leave(sit, getUp, 0.1f, AnimatorConditionMode.NotEqual, 2f, "Pose");
            WeaponLayerBuilder.Return(getUp, locomotion, 0.85f, 0.15f);
            foreach (AnimatorState pose in new[] { talk, sit })
                CharacterAnimatorBuilder.Connect(pose, crouch, 0.25f, (AnimatorConditionMode.If, "Crouch"));

            AnimatorStateMachine arm = WeaponLayerBuilder.AddLayer(controller, "PointingArm", RightArmMask());
            AnimatorState down = arm.AddState("Down"); // no motion: the body layer shows through
            AnimatorState point = WeaponLayerBuilder.Clip(arm, "Point", "Pistol_Aim_Neutral"); // arm straight out, first finger out
            if (point == null) return;
            arm.defaultState = down;
            CharacterAnimatorBuilder.Connect(down, point, 0.25f, (AnimatorConditionMode.If, "Point"));
            CharacterAnimatorBuilder.Connect(point, down, 0.3f, (AnimatorConditionMode.IfNot, "Point"));
            CharacterAnimatorBuilder.Save(controller);
        }

        private static void Leave(AnimatorState from, AnimatorState to, float duration, AnimatorConditionMode mode, float value, string parameter)
        {
            AnimatorStateTransition leave = from.AddTransition(to);
            leave.hasExitTime = false;
            leave.duration = duration;
            leave.AddCondition(mode, value, parameter);
        }

        private static AvatarMask RightArmMask()
        {
            var mask = AssetDatabase.LoadAssetAtPath<AvatarMask>(ArmMaskPath);
            if (mask != null) return mask;
            mask = new AvatarMask();
            for (int i = 0; i < (int)AvatarMaskBodyPart.LastBodyPart; i++)
                mask.SetHumanoidBodyPartActive((AvatarMaskBodyPart)i, i == (int)AvatarMaskBodyPart.RightArm || i == (int)AvatarMaskBodyPart.RightFingers);
            AssetDatabase.CreateAsset(mask, ArmMaskPath);
            return mask;
        }

        public static RuntimeAnimatorController EnsureLantern(GuardProfile guard)
        {
            var existing = AssetDatabase.LoadAssetAtPath<AnimatorController>(LanternControllerPath);
            if (existing != null) return existing;
            if (!CharacterAnimatorBuilder.BuildGuard(guard, LanternControllerPath)) return null;
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(LanternControllerPath);

            controller.AddParameter(new AnimatorControllerParameter { name = "Lantern", type = AnimatorControllerParameterType.Bool, defaultBool = true });
            AnimatorStateMachine machine = WeaponLayerBuilder.AddLayer(controller, "LanternArm", RightArmMask());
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
