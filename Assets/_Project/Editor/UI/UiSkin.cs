// The look of the UI in one place: which picture of Art/UI/Sprites goes on which part. The builders ask for a kind of box
// (a paper page, a dark HUD card, a brass button) and never name a picture themselves.
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Axiom.EditorTools
{
    public static class UiSkin
    {
        private const string Folder = "Assets/_Project/Art/UI/";
        private static readonly Color DarkBox = new Color32(0x1B, 0x1D, 0x24, 0xF6);

        public static Sprite Sprite(string name)
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{Folder}{name}.png");
            if (sprite == null) Debug.LogError($"[AXIOM] UI picture missing: {Folder}{name}.png");
            return sprite;
        }

        // Puts a picture on an image. border: size of the 9-slice corners compared with the picture (0.5 = half as large).
        public static Image Dress(Image image, string name, Color? tint = null, float border = 1f)
        {
            image.sprite = Sprite("Sprites/" + name);
            image.color = tint ?? Color.white;
            image.type = image.sprite.border == Vector4.zero ? Image.Type.Simple : Image.Type.Sliced;
            image.pixelsPerUnitMultiplier = 1f / border;
            return image;
        }

        // A picture on top of a box, left out of the box's layout: rims, ornaments, seals.
        public static Image Overlay(Transform box, string name, string picture, Color? tint = null, float border = 1f, float inset = 0f)
        {
            Image image = Dress(UiKit.Image(box, name, Color.white), picture, tint, border);
            image.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            UiKit.Stretch(image.rectTransform, inset);
            return image;
        }

        // A menu page in the middle of the screen: paper (or dark for Game Over) in a brass frame, with a leaf line inside it.
        // It takes the size of its content. Returns the box for the content; the frame is its parent.
        public static Image Page(Transform dim, float spacing, float minWidth, bool dark = false)
        {
            var centre = new Vector2(0.5f, 0.5f);
            Image frame = UiKit.Image(dim, "Frame", Color.clear);
            UiKit.Place(frame.rectTransform, centre, centre, Vector2.zero, Vector2.zero);
            Image box = UiLayout.FitBox(frame, UiKit.Paper, 14f, new RectOffset(84, 84, 66, 62), spacing, minWidth: minWidth);
            if (dark) box.color = DarkBox;
            else Dress(box, "UI_Paper");
            Overlay(box.transform, "Leaves", "UI_LeafFrame", dark ? new Color(0.69f, 0.55f, 0.34f, 0.35f) : new Color(0.45f, 0.33f, 0.16f, 0.45f), 0.5f, 26f);
            Overlay(frame.transform, "Brass", "UI_Frame");
            return box;
        }

        // The three points of AXIOM on the upper edge of a page.
        public static void Crown(Image box)
        {
            Image emblem = Overlay(box.transform.parent, "Emblem", "UI_Emblem");
            UiKit.Place(emblem.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(0f, -8f), new Vector2(104f, 104f));
            Image back = UiKit.Image(emblem.transform.parent, "EmblemBack", Color.white);
            back.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            back.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
            back.color = UiKit.Ink;
            UiKit.Place(back.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(0f, -8f), new Vector2(92f, 92f));
            back.transform.SetSiblingIndex(emblem.transform.GetSiblingIndex());
        }

        // A dark enamel card in a thin brass rim, for everything that lies on the game picture. fill: the box inside, which only
        // carries the content then.
        public static void Card(Image rim, Image fill = null, float opacity = 1f)
        {
            Dress(rim, "UI_Slot", new Color(1f, 1f, 1f, opacity), 0.55f);
            if (fill != null) fill.color = Color.clear;
        }

        public static void Button(Button button)
        {
            Dress((Image)button.targetGraphic, "UI_Button_Normal", border: 0.6f);
            button.transition = Selectable.Transition.SpriteSwap;
            Sprite selected = Sprite("Sprites/UI_Button_Selected");
            button.spriteState = new SpriteState
            {
                highlightedSprite = selected, selectedSprite = selected,
                pressedSprite = Sprite("Sprites/UI_Button_Pressed"), disabledSprite = Sprite("Sprites/UI_Button_Disabled"),
            };
        }
    }
}
