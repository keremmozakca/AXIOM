// Builds the settings panel in edit mode, in the same style as the pause menu: a dim layer, a brass frame,
// the title, one row per volume channel (name, slider, percentage), the player-option rows (look sensitivity
// slider, Invert Y, Quality, Difficulty and Language buttons) and a Back button. The panel starts hidden.
using Axiom.Audio;
using Axiom.Core;
using Axiom.Player;
using Axiom.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Axiom.EditorTools
{
    public static class SettingsMenuBuilder
    {
        private const float RowHeight = 52f;
        private const float RowSpacing = 14f;
        private const int OptionRows = 5;
        public const string OptionsPath = "Assets/_Project/Data/Player/PlayerOptions.asset";

        public static PlayerOptions LoadOrCreateOptions() => EditorAssetUtils.LoadOrCreate<PlayerOptions>(OptionsPath);

        // gameState is null in the main menu (nothing to unpause there).
        public static SettingsMenuView Build(Transform canvas, VolumeSettings volume, EventSystem eventSystem,
            GameStateManager gameState, Color dimColour)
        {
            UnityEngine.UI.Image dim = UiKit.Image(canvas, "SettingsMenu", dimColour, raycastTarget: true);
            UiKit.Stretch(dim.rectTransform);
            var group = dim.gameObject.AddComponent<CanvasGroup>();

            int rows = volume.Count;
            float rowsHeight = rows * RowHeight + (rows - 1) * RowSpacing;
            float optionsHeight = OptionRows * RowHeight + (OptionRows - 1) * RowSpacing;
            var centre = new Vector2(0.5f, 0.5f);
            var top = new Vector2(0.5f, 1f);
            var bottom = new Vector2(0.5f, 0f);

            UnityEngine.UI.Image frame = UiKit.Image(dim.transform, "Frame", UiKit.Brass);
            UiKit.Place(frame.rectTransform, centre, centre, Vector2.zero,
                new Vector2(820f, 170f + rowsHeight + 30f + optionsHeight + 130f));
            UnityEngine.UI.Image box = UiKit.Image(frame.transform, "Box", UiKit.Paper);
            UiKit.Stretch(box.rectTransform, 6f);

            TextMeshProUGUI title = UiKit.LocalText(box.transform, "Title", "settings.title", 56f, UiKit.Ink, style: FontStyles.Bold);
            UiKit.Place(title.rectTransform, top, top, new Vector2(0f, -40f), new Vector2(760f, 90f));

            RectTransform column = UiKit.ButtonColumn(box.transform, "Volumes", RowSpacing);
            UiKit.Place(column, top, top, new Vector2(0f, -160f), new Vector2(700f, rowsHeight));

            var sliders = new UnityEngine.UI.Slider[rows];
            var values = new TextMeshProUGUI[rows];
            for (int i = 0; i < rows; i++) BuildRow(column, volume.LabelKey(i), out sliders[i], out values[i]);

            RectTransform optionColumn = UiKit.ButtonColumn(box.transform, "Options", RowSpacing);
            UiKit.Place(optionColumn, top, top, new Vector2(0f, -160f - rowsHeight - 30f), new Vector2(700f, optionsHeight));
            PlayerOptionsRows optionRows = BuildOptions(optionColumn);
            BuildDifficultyRow(optionColumn, inGame: gameState != null);
            BuildLanguageRow(optionColumn);

            RectTransform backColumn = UiKit.ButtonColumn(box.transform, "Footer", 0f);
            UiKit.Place(backColumn, bottom, bottom, new Vector2(0f, 40f), new Vector2(320f, 64f));
            UnityEngine.UI.Button back = UiKit.Button(backColumn, "BackButton", "menu.back");

            var view = dim.gameObject.AddComponent<SettingsMenuView>();
            EditorAssetUtils.Wire(view, ("group", group), ("firstSelected", sliders[0]), ("eventSystem", eventSystem),
                ("volume", volume), ("backButton", back), ("gameState", gameState), ("optionRows", optionRows));
            var so = new SerializedObject(view);
            SetArray(so.FindProperty("sliders"), sliders);
            SetArray(so.FindProperty("valueLabels"), values);
            so.ApplyModifiedPropertiesWithoutUndo();

            group.alpha = 0f; // hidden in edit mode too (the view also hides itself in Awake)
            return view;
        }

        // Look sensitivity (a slider like the volumes), then the Invert Y and Quality buttons, which show their state.
        private static PlayerOptionsRows BuildOptions(Transform column)
        {
            BuildRow(column, "settings.look", out UnityEngine.UI.Slider sensitivity, out TextMeshProUGUI sensitivityValue);
            UnityEngine.UI.Button invert = UiKit.Button(column, "InvertYButton", "settings.invert_off");
            invert.GetComponent<UnityEngine.UI.LayoutElement>().preferredHeight = RowHeight;
            UnityEngine.UI.Button quality = UiKit.Button(column, "QualityButton", "");
            quality.GetComponent<UnityEngine.UI.LayoutElement>().preferredHeight = RowHeight;
            var rows = column.gameObject.AddComponent<PlayerOptionsRows>();
            EditorAssetUtils.Wire(rows, ("options", LoadOrCreateOptions()), ("sensitivitySlider", sensitivity),
                ("sensitivityLabel", sensitivityValue), ("invertButton", invert),
                ("invertLabel", invert.GetComponentInChildren<LocalizedText>()), ("qualityButton", quality),
                ("qualityLabel", quality.GetComponentInChildren<LocalizedText>()));
            return rows;
        }

        private static void BuildDifficultyRow(Transform column, bool inGame)
        {
            UnityEngine.UI.Button button = UiKit.Button(column, "DifficultyButton", "");
            button.GetComponent<UnityEngine.UI.LayoutElement>().preferredHeight = RowHeight;
            var row = button.gameObject.AddComponent<DifficultyRow>();
            EditorAssetUtils.Wire(row, ("difficulty", DifficultySetupTool.LoadOrCreateSettings()), ("button", button),
                ("label", button.GetComponentInChildren<LocalizedText>()));
            EditorAssetUtils.SetBool(row, "inGame", inGame);
        }

        private static void BuildLanguageRow(Transform column)
        {
            UnityEngine.UI.Button button = UiKit.Button(column, "LanguageButton", "settings.language");
            button.GetComponent<UnityEngine.UI.LayoutElement>().preferredHeight = RowHeight;
            EditorAssetUtils.Wire(button.gameObject.AddComponent<LanguageRow>(), ("language", LocalizationSetupTool.LoadOrCreateSettings()),
                ("button", button));
        }

        // Label on the left, slider in the middle, percentage on the right.
        private static void BuildRow(Transform column, string key, out UnityEngine.UI.Slider slider, out TextMeshProUGUI value)
        {
            RectTransform row = UiKit.Rect(column, key.Substring(key.IndexOf('.') + 1) + "Row");
            row.gameObject.AddComponent<UnityEngine.UI.LayoutElement>().preferredHeight = RowHeight;

            TextMeshProUGUI name = UiKit.LocalText(row, "Label", key, 32f, UiKit.Ink, TextAlignmentOptions.Left, FontStyles.Bold);
            Span(name.rectTransform, 0f, 0.27f);
            slider = UiKit.Slider(row, "Slider");
            Span((RectTransform)slider.transform, 0.29f, 0.85f);
            value = UiKit.Text(row, "Value", "100%", 28f, UiKit.Ink, TextAlignmentOptions.Right);
            Span(value.rectTransform, 0.86f, 1f);
        }

        private static void Span(RectTransform rect, float from, float to)
        {
            rect.anchorMin = new Vector2(from, 0f);
            rect.anchorMax = new Vector2(to, 1f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static void SetArray(SerializedProperty list, Object[] items)
        {
            list.arraySize = items.Length;
            for (int i = 0; i < items.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
        }
    }
}
