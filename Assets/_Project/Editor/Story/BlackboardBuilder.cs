// The writing on the lecture hall's blackboard (called by setup step 23). The drawings and formulas are part of the board's
// picture (Tools/make_board_and_flags.py), because they are the same in every language. This adds what changes:
//   the two titles and the controls, chalk-coloured texts with key pictures (GDD: the lecture teaches the controls); they
//   follow the language and the device, so a player with a gamepad reads gamepad buttons;
//   three highlights, inactive until the Timeline switches them on while Lenz speaks (ChalkHighlight).
// Places are given in metres from the top left corner of the slate, 8 x 2.5 m, as in the Python script.
using Axiom.Story;
using TMPro;
using UnityEditor;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class BlackboardBuilder
    {
        public struct Highlights
        {
            public GameObject lens, resonance, rules;
        }

        private static readonly Vector3 TopLeft = new Vector3(4f, 1.75f, 0.14f); // the students look along -Z, so left is +X
        private static readonly Vector2 Slate = new Vector2(8f, 2.5f);
        private static readonly Color Chalk = new Color(0.87f, 0.76f, 0.6f, 0.95f); // the drawings in the light of the lamps; the letters are unlit
        private const float FacesStudents = 180f;

        // Seconds in the Timeline: when Lenz speaks about the formula, resonance and "the board, please".
        public static readonly (float start, float length) LensTime = (11.6f, 5.7f), ResonanceTime = (17.7f, 6.7f), RulesTime = (29.2f, 5.1f);

        public static Highlights Build(Transform root)
        {
            Transform board = new GameObject("Blackboard").transform;
            board.SetParent(root, false);
            Label(board, "Title", "board.title", new Rect(2.95f, 0.1f, 1.85f, 0.4f), 2.1f, TextAlignmentOptions.Center);
            Label(board, "Rules_Title", "board.rules", new Rect(5.1f, 0.1f, 2.6f, 0.4f), 2.1f, TextAlignmentOptions.Center);
            Label(board, "Rules_Move", "board.rules_move", new Rect(5.07f, 0.6f, 1.58f, 1.75f), 1.65f, TextAlignmentOptions.Left);
            Label(board, "Rules_Gadgets", "board.rules_gadgets", new Rect(6.66f, 0.6f, 1.22f, 1.75f), 1.65f, TextAlignmentOptions.Left);

            Material glow = GlowMaterial();
            return new Highlights
            {
                lens = Highlight(board, "Chalk_Lens", new Rect(0.05f, 1.36f, 2.7f, 1.14f), glow, LensTime.length),
                resonance = Highlight(board, "Chalk_Resonance", new Rect(2.9f, 0.6f, 1.95f, 1.62f), glow, ResonanceTime.length),
                rules = Highlight(board, "Chalk_Rules", new Rect(4.93f, 0f, 3.07f, 2.5f), glow, RulesTime.length),
            };
        }

        private static Vector3 At(float x, float y, float inFront) => TopLeft + new Vector3(-x, -y, inFront);

        private static void Label(Transform board, string name, string key, Rect place, float size, TextAlignmentOptions alignment)
        {
            var go = new GameObject(name);
            go.transform.SetParent(board, false);
            go.transform.SetPositionAndRotation(At(place.center.x, place.center.y, 0.012f), Quaternion.Euler(0f, FacesStudents, 0f));
            var text = go.AddComponent<TextMeshPro>();
            text.font = UiFonts.Get(UiFont.Hand).asset;
            text.fontSharedMaterial = ChalkLetters(text.font);
            text.spriteAsset = UiGlyphs.Icons();
            text.rectTransform.sizeDelta = place.size;
            text.color = Chalk;
            text.alignment = alignment;
            text.textWrappingMode = TextWrappingModes.NoWrap; // the rows stay rows in every language
            text.enableAutoSizing = true;
            text.fontSizeMax = size;
            text.fontSizeMin = size * 0.7f;
            text.fontSize = size;
            UiKit.Localized(text, key);
        }

        // Bolder than the font itself, and with grain: chalk does not cover the slate.
        private static Material ChalkLetters(TMP_FontAsset font)
        {
            const string path = "Assets/_Project/Art/UI/Fonts/LaBelleAurore Chalk.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(font.material);
                AssetDatabase.CreateAsset(material, path);
            }
            material.shader = Shader.Find("TextMeshPro/Distance Field"); // the simple one has no picture on the letters
            material.SetTexture(ShaderUtilities.ID_FaceTex, AssetDatabase.LoadAssetAtPath<Texture2D>(PropTextureImport.Folder + "chalk_grain.png"));
            material.SetFloat(ShaderUtilities.ID_FaceDilate, 0.22f);
            EditorUtility.SetDirty(material);
            return material;
        }

        private static GameObject Highlight(Transform board, string name, Rect place, Material material, float seconds)
        {
            // The picture's origin is at the bottom left.
            var part = new Rect(place.x / Slate.x, 1f - place.yMax / Slate.y, place.width / Slate.x, place.height / Slate.y);
            Mesh mesh = SheetMesh.Make(name, place.size, part);
            MeshRenderer renderer = SheetMesh.Place(board, name, mesh, material, At(place.x, place.y, 0.006f), FacesStudents);
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            var highlight = renderer.gameObject.AddComponent<ChalkHighlight>();
            EditorAssetUtils.Wire(highlight, ("chalk", renderer));
            EditorAssetUtils.SetFloat(highlight, "seconds", seconds);
            renderer.gameObject.SetActive(false);
            return renderer.gameObject;
        }

        private static Material GlowMaterial()
        {
            const string path = "Assets/_Project/Art/Materials/Props/M_Chalk_Glow.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
                AssetDatabase.CreateAsset(material, path);
            }
            material.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(PropTextureImport.Folder + "blackboard_glow.png"));
            InteriorPropMaterials.MakeTransparent(material);
            EditorUtility.SetDirty(material);
            return material;
        }
    }
}
