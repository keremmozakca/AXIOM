// BODY KEY CHECK — Play mode test of the two rules of P3 that could spoil a game. Press Play in Academy, wait for the first
// objective, then run AXIOM/Debug/Check Body Hiding (Key and Hit). It logs "[CHECK]" lines:
//   being hit lets go of the body; the archive key can still be taken after its carrier was hidden under a canvas sheet
//   (otherwise the player could lock himself out of the Library archive).
using System.Linq;
using Axiom.AI.Guard;
using Axiom.Core.Objectives;
using Axiom.Player;
using Axiom.World;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using static Axiom.EditorTools.PlayCheck;

namespace Axiom.EditorTools
{
    public static class BodyKeyCheck
    {
        [MenuItem("AXIOM/Debug/Check Body Hiding (Key and Hit)")]
        private static async void Run()
        {
            using var check = new PlayCheck();
            await check.Begin();
            var drag = check.Health.GetComponent<PlayerBodyDrag>();
            var interactor = drag.GetComponent<PlayerInteractor>();
            HidingPlace sheet = HidingPlace.All.First(p => p.name == "Canvas_Library_Alcove");
            GuardBody body = await BodyHidingCheck.LayDown(check, "Guard_Library_Archivist", sheet.transform.position + Vector3.right * 2.6f, 90f);
            var key = body.GetComponent<GuardKeyCarrier>();

            await BodyHidingCheck.Grab(check, drag);
            bool held = drag.IsDragging;
            check.Health.TakeDamage(5f, check.Player.position + Vector3.forward);
            await Seconds(0.6f);
            Report("being hit lets go", held && !drag.IsDragging, $"(held before {held}, let go because: {drag.LetGoBecause ?? "-"})");

            var objectives = Object.FindFirstObjectByType<ObjectiveManager>();
            for (int i = 0; i < 12 && !key.CanInteract && objectives.Current != null; i++)
            {
                objectives.Complete(objectives.Current);
                await Seconds(0.2f);
            }
            body.HideIn(sheet);
            await Seconds(1f);
            Vector3 beside = sheet.transform.position + sheet.transform.right * 1.1f;
            DebugTeleportMenu.Teleport(beside + Vector3.up * 0.05f, Quaternion.LookRotation(-sheet.transform.right).eulerAngles.y);
            await Seconds(0.5f);
            string prompt = interactor.Focused?.PromptKey ?? "nothing";
            ObjectiveData before = objectives.Current;
            await Until(() => { if (objectives.Current == before) check.Pad.Hold(GamepadButton.North); return objectives.Current != before; }, 4f);
            Report("the key can be taken from a hidden body", body.IsHidden && prompt == "prompt.take_key" && objectives.Current != before,
                $"(hidden {body.IsHidden}, prompt {prompt}, objective {before?.name} -> {objectives.Current?.name})");
        }

        [MenuItem("AXIOM/Debug/Check Body Hiding (Key and Hit)", true)]
        private static bool OnlyInPlayMode() => Application.isPlaying;
    }
}
