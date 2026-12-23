// Builds the moving night picture behind the main menu: sky, city, fog, Academy with its lit windows, fog in front, a shade on the
// left where the menu stands, and a vignette. The pictures come from AXIOM/Art/Render Main Menu Backdrop.
using Axiom.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Axiom.EditorTools
{
    public static class MenuBackdropBuilder
    {
        private const float OverhangX = 58f, OverhangY = 33f; // the picture is a little larger than the screen, so that it can drift

        public static void Build(Transform canvas)
        {
            Image root = UiKit.Image(canvas, "Backdrop", UiKit.Night);
            UiKit.Stretch(root.rectTransform);

            RectTransform sky = Layer(root.transform, "BG_Sky"), city = Layer(root.transform, "BG_City");
            RawImage farFog = FogStrip(root.transform, "Fog_Far", 0.3f, 0.62f, new Color(0.45f, 0.55f, 0.85f, 0.3f));
            RectTransform near = Layer(root.transform, "BG_Near");
            RectTransform lights = Layer(near, "BG_Lights");
            UiKit.Stretch(lights);
            var windows = lights.gameObject.AddComponent<CanvasGroup>();
            windows.alpha = 0.4f;
            windows.interactable = windows.blocksRaycasts = false;
            RawImage nearFog = FogStrip(root.transform, "Fog_Near", -0.06f, 0.3f, new Color(0.55f, 0.62f, 0.85f, 0.34f));
            UiKit.Stretch(UiSkin.Dress(UiKit.Image(root.transform, "Shade", Color.white), "UI_Shade", new Color(0.02f, 0.03f, 0.08f, 0.88f)).rectTransform);
            UiKit.Stretch(UiSkin.Dress(UiKit.Image(root.transform, "Vignette", Color.white), "UI_Vignette").rectTransform);

            var view = root.gameObject.AddComponent<MenuBackdrop>();
            EditorAssetUtils.Wire(view, ("windows", windows));
            var so = new SerializedObject(view);
            SerializedProperty layers = so.FindProperty("layers"), fogs = so.FindProperty("fogs");
            layers.arraySize = 3;
            SetLayer(layers, 0, sky, 6f);
            SetLayer(layers, 1, city, 18f);
            SetLayer(layers, 2, near, 44f);
            fogs.arraySize = 2;
            SetFog(fogs, 0, farFog, 0.006f);
            SetFog(fogs, 1, nearFog, -0.011f);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static RectTransform Layer(Transform parent, string picture)
        {
            Image image = UiKit.Image(parent, picture, Color.white);
            image.sprite = UiSkin.Sprite("Backdrop/" + picture);
            RectTransform rect = UiKit.Stretch(image.rectTransform);
            rect.offsetMin = new Vector2(-OverhangX, -OverhangY);
            rect.offsetMax = new Vector2(OverhangX, OverhangY);
            return rect;
        }

        // A RawImage, because its picture can be scrolled (uvRect).
        private static RawImage FogStrip(Transform parent, string name, float bottom, float top, Color colour)
        {
            RectTransform rect = UiKit.Stretch(UiKit.Rect(parent, name));
            rect.anchorMin = new Vector2(0f, bottom);
            rect.anchorMax = new Vector2(1f, top);
            var image = rect.gameObject.AddComponent<RawImage>();
            image.texture = UiSkin.Sprite("Sprites/UI_Fog").texture;
            image.color = colour;
            image.raycastTarget = false;
            return image;
        }

        private static void SetLayer(SerializedProperty list, int index, RectTransform rect, float drift)
        {
            list.GetArrayElementAtIndex(index).FindPropertyRelative("rect").objectReferenceValue = rect;
            list.GetArrayElementAtIndex(index).FindPropertyRelative("drift").floatValue = drift;
        }

        private static void SetFog(SerializedProperty list, int index, RawImage image, float speed)
        {
            list.GetArrayElementAtIndex(index).FindPropertyRelative("image").objectReferenceValue = image;
            list.GetArrayElementAtIndex(index).FindPropertyRelative("speed").floatValue = speed;
        }
    }
}
