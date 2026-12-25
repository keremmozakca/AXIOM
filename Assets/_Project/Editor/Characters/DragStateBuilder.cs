// The "Drag" state of the player's Animator Controller (P3): he pulls a body, so it is the crouched walk played backwards.
// The parameter "Dragging" (PlayerDragPose) leads into it from Locomotion and Crouch and back to Crouch. The IK pass of the
// first layer is switched on, so that PlayerDragPose can put his hands under the guard's arms.
// Adds itself to a controller that has no such state yet, so step 31 can run without rebuilding the characters (step 8).
using System.Linq;
using UnityEditor.Animations;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class DragStateBuilder
    {
        private const string StateName = "Drag", Parameter = "Dragging";

        public static bool Add(AnimatorController controller, float dragSpeed)
        {
            AnimatorStateMachine machine = controller.layers[0].stateMachine;
            AnimatorState Find(string name) => machine.states.Select(s => s.state).FirstOrDefault(s => s.name == name);
            if (Find(StateName) != null) return true;
            AnimatorState locomotion = Find("Locomotion"), crouch = Find("Crouch");
            if (locomotion == null || crouch == null) return false;

            controller.AddParameter(Parameter, AnimatorControllerParameterType.Bool);
            AnimatorState drag = CharacterAnimatorBuilder.AddBlendState(controller, StateName, dragSpeed,
                ("Crouch_Idle_Loop", 0f), ("Crouch_Fwd_Loop", CharacterAnimatorBuilder.CrouchWalkClipSpeed));
            if (drag == null) return false;
            drag.speed = -1f; // backwards
            CharacterAnimatorBuilder.Connect(locomotion, drag, 0.25f, (AnimatorConditionMode.If, Parameter));
            CharacterAnimatorBuilder.Connect(crouch, drag, 0.25f, (AnimatorConditionMode.If, Parameter));
            CharacterAnimatorBuilder.Connect(drag, crouch, 0.25f, (AnimatorConditionMode.IfNot, Parameter));

            AnimatorControllerLayer[] layers = controller.layers; // a copy: it has to be put back
            layers[0].iKPass = true;
            controller.layers = layers;
            CharacterAnimatorBuilder.Save(controller);
            return true;
        }
    }
}
