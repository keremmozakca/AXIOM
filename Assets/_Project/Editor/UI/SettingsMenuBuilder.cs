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
        private const float RowHeight = 50f;
        private const float RowSpacing = 12f;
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
            var centre = new Vector2(0.5f, 0.5f);

            UnityEngine.UI.Image frame = UiKit.Image(dim.transform, "Frame", UiKit.Brass);
            UiKit.Place(frame.rectTransform, centre, centre, Vector2.zero, Vector2.zero);
            UnityEngine.UI.Image box = UiLayout.FitBox(frame, UiKit.Paper, 6f, new RectOffset(56, 56, 40, 40), 26f, minWidth: 820f);

            TextMeshProUGUI title = UiKit.LocalText(box.transform, "Title", "settings.title", 56f, UiKit.Ink, style: FontStyles.Bold);
            UiLayout.Fitted(title, wraps: false);

            SliderGrid grid = BuildGrid(box.transform);
            var sliders = new UnityEngine.UI.Slider[rows];
            var values = new TextMeshProUGUI[rows];
            for (int i = 0; i < rows; i++) BuildRow(grid, volume.LabelKey(i), out sliders[i], out values[i]);
            BuildRow(grid, "settings.look", out UnityEngine.UI.Slider look, out TextMeshProUGUI lookValue);

            RectTransform optionColumn = UiKit.ButtonColumn(box.transform, "Options", RowSpacing);
            PlayerOptionsRows optionRows = BuildOptions(optionColumn, look, lookValue);
            BuildDifficultyRow(optionColumn, inGame: gameState != null);
            BuildLanguageRow(optionColumn);

            UnityEngine.UI.Button back = UiLayout.Footer(box.transform, "BackButton", "menu.back");
            UiLayout.Apply(frame);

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

        // The Invert Y and Quality buttons, which show their state; the look slider belongs to them as well.
        private static PlayerOptionsRows BuildOptions(Transform column, UnityEngine.UI.Slider sensitivity, TextMeshProUGUI sensitivityValue)
        {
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

        private struct SliderGrid
        {
            public Transform Names, Sliders, Values;
        }

        // Three columns: the names are as wide as the longest one of the language, the sliders take the space that is left.
        private static SliderGrid BuildGrid(Transform box)
        {
            RectTransform grid = UiLayout.Row(box, "Sliders", 28f);
            var columns = new SliderGrid
            {
                Names = UiKit.ButtonColumn(grid, "Names", RowSpacing),
                Sliders = UiKit.ButtonColumn(grid, "Bars", RowSpacing),
                Values = UiKit.ButtonColumn(grid, "Values", RowSpacing),
            };
            UnityEngine.UI.LayoutElement bars = UiLayout.Min(columns.Sliders.gameObject, 400f);
            bars.flexibleWidth = 1f;
            UiLayout.Min(columns.Values.gameObject, 90f);
            return columns;
        }

        private static void BuildRow(SliderGrid grid, string key, out UnityEngine.UI.Slider slider, out TextMeshProUGUI value)
        {
            string row = key.Substring(key.IndexOf('.') + 1);
            TextMeshProUGUI name = UiKit.LocalText(grid.Names, row, key, 30f, UiKit.Ink, TextAlignmentOptions.MidlineLeft, FontStyles.Bold);
            UiLayout.Fitted(name, wraps: false);
            UiLayout.Height(name.gameObject, RowHeight);
            slider = UiKit.Slider(grid.Sliders, row);
            UiLayout.Height(slider.gameObject, RowHeight);
            value = UiKit.Text(grid.Values, row, "100%", 28f, UiKit.Ink, TextAlignmentOptions.MidlineRight);
            UiLayout.Height(value.gameObject, RowHeight);
        }

        private static void SetArray(SerializedProperty list, Object[] items)
        {
            list.arraySize = items.Length;
            for (int i = 0; i < items.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
        }
    }
}
