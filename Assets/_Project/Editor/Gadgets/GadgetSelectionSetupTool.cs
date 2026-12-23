// Edit-mode tool. Menu: AXIOM/Setup/19. Add Gadget Selection (Academy).
//   1. Wires the gadget-choice actions into PlayerInputReader: Gadget1-3 (keys 1, 2, 3), Next (mouse wheel up,
//      D-pad right), Previous (mouse wheel down, D-pad left) — bindings live in Data/Input/InputSystem_Actions.
//   2. Adds the GadgetSelector to the player and gives each gadget its short HUD name.
//   3. Builds the HUD gadget wheel (three slots above the charges panel, bottom right).
// Run "18. Add Volta Trap" before it. Saves Academy.unity. Safe to run again.
using Axiom.Gadgets;
using Axiom.Player;
using Axiom.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class GadgetSelectionSetupTool
    {
        private const string AcademyScenePath = "Assets/_Project/Scenes/Academy.unity";
        private const int SlotCount = 3;
        private const float SlotHeight = 146f;

        [MenuItem("AXIOM/Setup/19. Add Gadget Selection (Academy)")]
        public static void Run()
        {
            if (!UiKit.EnsureTmpEssentials()) return;
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.path != AcademyScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                scene = EditorSceneManager.OpenScene(AcademyScenePath, OpenSceneMode.Single);
            }
            GameObject player = EditorAssetUtils.FindOrCreateRoot("Player");
            Transform hud = EditorAssetUtils.FindOrCreateRoot("UI").transform.Find("HUD_Canvas");
            if (!player.TryGetComponent(out PlayerInputReader input) || !player.TryGetComponent(out GadgetBelt belt) || hud == null)
            {
                Debug.LogError("[AXIOM] Player input, gadget belt or HUD missing. Run setup steps 2, 5, 7 and 18 first.");
                return;
            }

            EditorAssetUtils.WireArray(input, "gadgetSlots", new Object[]
                { PlayerSetupTool.ActionRef("Gadget1"), PlayerSetupTool.ActionRef("Gadget2"), PlayerSetupTool.ActionRef("Gadget3") });
            EditorAssetUtils.Wire(input, ("nextGadget", PlayerSetupTool.ActionRef("Next")),
                ("previousGadget", PlayerSetupTool.ActionRef("Previous")));
            EditorAssetUtils.Wire(EditorAssetUtils.GetOrAdd<GadgetSelector>(player), ("input", input), ("belt", belt));

            var beltSo = new SerializedObject(belt);
            SerializedProperty gadgets = beltSo.FindProperty("gadgets");
            string[] textKeys = { "gadget.resonator", "gadget.volta" };
            string[] icons = { "UI_Icon_Resonator", "UI_Icon_Volta" }; // the lens gets its own in step 22
            for (int i = 0; i < gadgets.arraySize && i < textKeys.Length; i++)
            {
                var data = gadgets.GetArrayElementAtIndex(i).objectReferenceValue as GadgetData;
                if (data == null) continue;
                data.textKey = textKeys[i];
                data.icon = UiSkin.Sprite("Sprites/" + icons[i]);
                EditorUtility.SetDirty(data);
            }
            AssetDatabase.SaveAssets();

            BuildWheel(hud, belt);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[AXIOM] Gadget selection added: keys 1-3, mouse wheel, D-pad, HUD gadget wheel.");
        }

        private static void BuildWheel(Transform hud, GadgetBelt belt)
        {
            Transform old = hud.Find("GadgetWheel");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var corner = new Vector2(1f, 0f);
            RectTransform wheel = UiKit.Place(UiKit.Rect(hud, "GadgetWheel"), corner, corner, new Vector2(-48f, 122f), new Vector2(460f, SlotHeight));

            const float gap = 8f;
            float width = (460f - gap * (SlotCount - 1)) / SlotCount;
            var slots = new GadgetWheelView.Slot[SlotCount];
            var left = new Vector2(0f, 0.5f);
            for (int i = 0; i < SlotCount; i++)
            {
                UnityEngine.UI.Image frame = UiKit.Image(wheel, $"Slot_{i + 1}", UiKit.Brass);
                UiKit.Place(frame.rectTransform, left, left, new Vector2(i * (width + gap), 0f), new Vector2(width, SlotHeight));
                UnityEngine.UI.Image box = UiKit.Image(frame.transform, "Box", UiKit.Ink);
                UiKit.Stretch(box.rectTransform, 4f);
                UiSkin.Card(frame, box);
                UnityEngine.UI.Image icon = UiKit.Image(box.transform, "Icon", Color.white);
                UiKit.Place(icon.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 4f), new Vector2(78f, 78f));
                icon.preserveAspect = true;

                TextMeshProUGUI key = UiKit.Text(box.transform, "Key", (i + 1).ToString(), 20f, UiKit.Gold,
                    TextAlignmentOptions.TopLeft, FontStyles.Bold);
                UiKit.Stretch(key.rectTransform, 13f);
                TextMeshProUGUI name = UiKit.LocalText(box.transform, "Name", "gadget.none", 19f, UiKit.Paper, TextAlignmentOptions.Bottom, FontStyles.Bold);
                UiKit.Stretch(name.rectTransform, 13f);
                name.fontSizeMin = 12f;
                name.textWrappingMode = TextWrappingModes.NoWrap; // one word: it gets smaller, it never breaks
                TextMeshProUGUI charges = UiKit.Text(box.transform, "Charges", "", 20f, UiKit.Paper,
                    TextAlignmentOptions.TopRight, FontStyles.Bold);
                UiKit.Stretch(charges.rectTransform, 13f);
                slots[i] = new GadgetWheelView.Slot { frame = frame, icon = icon, nameLabel = name.GetComponent<LocalizedText>(), chargesLabel = charges };
            }

            var view = wheel.gameObject.AddComponent<GadgetWheelView>();
            EditorAssetUtils.Wire(view, ("belt", belt));
            var so = new SerializedObject(view);
            SerializedProperty array = so.FindProperty("slots");
            array.arraySize = SlotCount;
            for (int i = 0; i < SlotCount; i++)
            {
                SerializedProperty element = array.GetArrayElementAtIndex(i);
                element.FindPropertyRelative("frame").objectReferenceValue = slots[i].frame;
                element.FindPropertyRelative("icon").objectReferenceValue = slots[i].icon;
                element.FindPropertyRelative("nameLabel").objectReferenceValue = slots[i].nameLabel;
                element.FindPropertyRelative("chargesLabel").objectReferenceValue = slots[i].chargesLabel;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
