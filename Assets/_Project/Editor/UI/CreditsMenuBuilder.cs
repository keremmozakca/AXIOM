// Builds the Credits page of the main menu in edit mode: two columns of entries (a heading and its names) and a Back button.
// Its texts are credits.<entry>.head and .body in AXIOM_Texts.csv; the full list with links is in the README. The CC BY works
// (music, voices) must stay named here with their licence.
using Axiom.UI;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Axiom.EditorTools
{
    public static class CreditsMenuBuilder
    {
        private const float ColumnWidth = 590f;
        private static readonly string[][] Columns =
        {
            new[] { "game", "music", "voices", "tools" },
            new[] { "characters", "sounds", "surfaces", "fonts", "ornaments" },
        };

        public static MenuPageView Build(Transform canvas, EventSystem eventSystem, Color dimColour)
        {
            Image dim = UiKit.Image(canvas, "CreditsMenu", dimColour, raycastTarget: true);
            UiKit.Stretch(dim.rectTransform);
            var group = dim.gameObject.AddComponent<CanvasGroup>();
            Image box = UiSkin.Page(dim.transform, 24f, 1000f);
            TextMeshProUGUI title = UiKit.LocalText(box.transform, "Title", "credits.title", 56f, UiKit.Ink, style: FontStyles.Bold);
            UiLayout.Fitted(title, wraps: false);

            RectTransform table = UiLayout.Row(box.transform, "Entries", 56f);
            foreach (string[] entries in Columns)
            {
                RectTransform column = UiKit.Rect(table, "Column");
                UiLayout.Column(column.gameObject, new RectOffset(), 4f, TextAnchor.UpperLeft);
                UiLayout.Min(column.gameObject, ColumnWidth).preferredWidth = ColumnWidth;
                foreach (string entry in entries) Entry(column, entry);
            }
            Button back = UiLayout.Footer(box.transform, "BackButton", "menu.back");
            UiLayout.Apply(box.transform.parent);

            var view = dim.gameObject.AddComponent<MenuPageView>();
            EditorAssetUtils.Wire(view, ("group", group), ("firstSelected", back), ("eventSystem", eventSystem), ("backButton", back));
            group.alpha = 0f; // hidden in edit mode too (the view also hides itself in Awake)
            return view;
        }

        private static void Entry(Transform column, string entry)
        {
            TextMeshProUGUI head = UiKit.LocalText(column, entry + "_Head", $"credits.{entry}.head", 21f, UiKit.DarkBrass, TextAlignmentOptions.TopLeft, FontStyles.Bold);
            UiLayout.Fitted(head, wraps: false);
            TextMeshProUGUI body = UiKit.LocalText(column, entry + "_Body", $"credits.{entry}.body", 21f, UiKit.Ink, TextAlignmentOptions.TopLeft);
            UiLayout.Fitted(body, wraps: true);
            body.margin = new Vector4(0f, 0f, 0f, 10f);
        }
    }
}
