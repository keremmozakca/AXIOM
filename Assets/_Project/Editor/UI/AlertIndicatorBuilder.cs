// Builds the alarm eye at the top centre of the HUD (AlertLevelView). Called by setup step 14, after the music step has made the
// AlertLevelManager. Rebuilt on every run.
using Axiom.AI;
using Axiom.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Axiom.EditorTools
{
    public static class AlertIndicatorBuilder
    {
        // One row per AlertLevel: Calm, Tense, Alarm.
        private static readonly (string eye, string key, Color colour, float opacity)[] Looks =
        {
            ("UI_Eye_Calm", "alert.calm", new Color(0.78f, 0.74f, 0.66f), 0.65f),
            ("UI_Eye_Tense", "alert.tense", new Color(0.96f, 0.74f, 0.32f), 1f),
            ("UI_Eye_Alarm", "alert.alarm", new Color(1f, 0.42f, 0.36f), 1f),
        };

        public static void Build(Transform hud)
        {
            Transform old = hud.Find("AlertLevel");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var alertLevel = Object.FindFirstObjectByType<AlertLevelManager>();
            if (alertLevel == null)
            {
                Debug.LogWarning("[AXIOM] No AlertLevelManager for the alarm eye. Run setup step 13, then 14 again.");
                return;
            }

            var top = new Vector2(0.5f, 1f);
            Image card = UiKit.Image(hud, "AlertLevel", Color.white);
            UiKit.Place(card.rectTransform, top, top, new Vector2(0f, -30f), new Vector2(190f, 112f));
            UiSkin.Card(card);
            Image eye = UiSkin.Dress(UiKit.Image(card.transform, "Eye", Color.white), Looks[0].eye);
            UiKit.Place(eye.rectTransform, top, new Vector2(0.5f, 0.5f), new Vector2(0f, -44f), new Vector2(106f, 66f));
            TextMeshProUGUI label = UiKit.LocalText(card.transform, "Label", Looks[0].key, 20f, Looks[0].colour, style: FontStyles.Bold);
            UiKit.Place(label.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 12f), new Vector2(164f, 28f));
            label.textWrappingMode = TextWrappingModes.NoWrap;

            var group = card.gameObject.AddComponent<CanvasGroup>();
            group.alpha = Looks[0].opacity;
            group.interactable = group.blocksRaycasts = false;
            var view = card.gameObject.AddComponent<AlertLevelView>();
            EditorAssetUtils.Wire(view, ("alertLevel", alertLevel), ("group", group), ("eye", eye), ("label", label.GetComponent<LocalizedText>()));
            var so = new SerializedObject(view);
            SerializedProperty looks = so.FindProperty("looks");
            looks.arraySize = Looks.Length;
            for (int i = 0; i < Looks.Length; i++)
            {
                SerializedProperty look = looks.GetArrayElementAtIndex(i);
                look.FindPropertyRelative("eye").objectReferenceValue = UiSkin.Sprite("Sprites/" + Looks[i].eye);
                look.FindPropertyRelative("textKey").stringValue = Looks[i].key;
                look.FindPropertyRelative("colour").colorValue = Looks[i].colour;
                look.FindPropertyRelative("opacity").floatValue = Looks[i].opacity;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
