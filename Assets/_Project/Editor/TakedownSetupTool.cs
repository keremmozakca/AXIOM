// Edit-mode tool. Menu: AXIOM/Setup/10. Add Takedown (Academy).
//   1. Runs "8. Build Animated Characters": the Animator Controllers get the Takedown and KnockedOut states,
//      and the guard prefab (now with GuardTakedownTarget) is rebuilt and the Courtyard guards re-placed.
//   2. Player: the Interact input, PlayerTakedown (wired to the motor and the noise channel) and the
//      PlayerAnimator's takedown reference.
//   3. HUD: the "HOLD [E]  TAKEDOWN" prompt (lower middle), hidden until a takedown is possible.
// Saves Academy.unity. Safe to run again.
using Axiom.Core.Events;
using Axiom.Player;
using Axiom.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class TakedownSetupTool
    {
        private const string NoiseChannelPath = "Assets/_Project/Data/Events/NoiseChannel.asset";

        [MenuItem("AXIOM/Setup/10. Add Takedown (Academy)")]
        public static void Run()
        {
            CharacterSetupTool.Run(); // opens and saves Academy.unity
            var scene = EditorSceneManager.GetActiveScene();

            GameObject player = EditorAssetUtils.FindOrCreateRoot("Player");
            var noiseChannel = AssetDatabase.LoadAssetAtPath<NoiseEventChannel>(NoiseChannelPath);
            if (noiseChannel == null || !player.TryGetComponent(out PlayerInputReader input)
                || !player.TryGetComponent(out PlayerMotor motor) || !player.TryGetComponent(out PlayerAnimator animator))
            {
                Debug.LogError("[AXIOM] Player or NoiseChannel missing. Run setup steps 2, 4 and 8 first.");
                return;
            }

            EditorAssetUtils.Wire(input, ("interact", PlayerSetupTool.ActionRef("Interact")));
            var takedown = EditorAssetUtils.GetOrAdd<PlayerTakedown>(player);
            EditorAssetUtils.Wire(takedown, ("input", input), ("motor", motor), ("noiseChannel", noiseChannel));
            EditorAssetUtils.Wire(animator, ("takedown", takedown));
            BuildPrompt(takedown);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[AXIOM] Takedown added: animations, guard targets, player takedown and HUD prompt.");
        }

        // Also called by step 14, which rebuilds the prompts of the HUD.
        public static void BuildPrompt(PlayerTakedown takedown)
        {
            Transform hud = EditorAssetUtils.FindOrCreateRoot("UI").transform.Find("HUD_Canvas");
            if (hud == null)
            {
                Debug.LogWarning("[AXIOM] No UI/HUD_Canvas. Run setup step 5, then this step again.");
                return;
            }
            Transform old = hud.Find("TakedownPrompt");
            if (old != null) Object.DestroyImmediate(old.gameObject);

            var bottom = new Vector2(0.5f, 0f);
            UnityEngine.UI.Image frame = UiKit.Image(hud, "TakedownPrompt", UiKit.Brass);
            UiKit.Place(frame.rectTransform, bottom, bottom, new Vector2(0f, 160f), Vector2.zero);
            UnityEngine.UI.Image box = UiLayout.FitBox(frame, UiKit.Ink, 3f, new RectOffset(28, 28, 6, 6), minWidth: 360f, minHeight: 56f);
            UiSkin.Card(frame, box);
            var label = UiKit.LocalText(box.transform, "Label", "", 24f, UiKit.Paper,
                TMPro.TextAlignmentOptions.Center, TMPro.FontStyles.Bold);
            UiLayout.Fitted(label, wraps: false);

            var group = frame.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.interactable = false;
            group.blocksRaycasts = false;
            var view = frame.gameObject.AddComponent<TakedownPromptView>();
            EditorAssetUtils.Wire(view, ("takedown", takedown), ("group", group), ("label", label.GetComponent<LocalizedText>()));
        }
    }
}
