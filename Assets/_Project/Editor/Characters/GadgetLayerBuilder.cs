// The gadget layer of the player's Animator Controller (I5): the upper body only, so the legs keep walking or crouching.
//   Throw : the overarm throw of the resonator. The clip starts with the arm already going back (offset), so that the hand is
//           in front 0.16 s after the button (ResonatorThrower.releaseDelay), and ends before its long follow-through.
//   Place : a short reach forward, for putting a Volta trap down.
// In "Empty" the layer has no motion and the first layer shows through. GadgetAnimator sets the triggers.
using UnityEditor.Animations;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class GadgetLayerBuilder
    {
        public static bool Add(AnimatorController controller)
        {
            controller.AddParameter("Throw", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Place", AnimatorControllerParameterType.Trigger);

            AnimatorStateMachine machine = WeaponLayerBuilder.AddLayer(controller, "Gadget", WeaponLayerBuilder.UpperBodyMask());
            AnimatorState empty = machine.AddState("Empty");
            machine.defaultState = empty;
            AnimatorState toss = WeaponLayerBuilder.Clip(machine, "Throw", "OverhandThrow");
            AnimatorState place = WeaponLayerBuilder.Clip(machine, "Place", "Interact");
            if (toss == null || place == null) return false;

            Start(empty, toss, "Throw", 0.05f, 0.14f);
            Start(empty, place, "Place", 0.12f, 0.1f);
            WeaponLayerBuilder.Return(toss, empty, 0.5f, 0.3f);
            WeaponLayerBuilder.Return(place, empty, 0.6f, 0.25f);
            return true;
        }

        private static void Start(AnimatorState from, AnimatorState to, string trigger, float blend, float offset)
        {
            AnimatorStateTransition transition = from.AddTransition(to);
            transition.hasExitTime = false;
            transition.duration = blend;
            transition.offset = offset; // part of the clip that is skipped
            transition.AddCondition(AnimatorConditionMode.If, 0f, trigger);
        }
    }
}
