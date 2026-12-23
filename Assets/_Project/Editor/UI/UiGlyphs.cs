// Makes and loads the assets behind the key pictures in texts: a TextMeshPro sprite asset from the sheet UI_KeyIcons.png (made by
// Tools/make_ui_textures.py from Art/UI/Icons, 8 in a row, in the order of the file names) and Data/UI/InputGlyphs.asset, which
// says which picture an action has on the keyboard and on the gamepad. Change Bindings below if a binding changes.
using System.IO;
using System.Linq;
using Axiom.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore;

namespace Axiom.EditorTools
{
    public static class UiGlyphs
    {
        private const string SheetPath = "Assets/_Project/Art/UI/Sprites/UI_KeyIcons.png";
        private const string IconsFolder = "Assets/_Project/Art/UI/Icons";
        private const string IconsPath = "Assets/_Project/Art/UI/Fonts/KeyIcons.asset";
        private const string GlyphsPath = "Assets/_Project/Data/UI/InputGlyphs.asset";
        private const int Cell = 128, PerRow = 8;

        private static readonly (string token, string keys, string pad)[] Bindings =
        {
            ("E", "keyboard_e", "xbox_button_y"), ("Q", "keyboard_q", "xbox_rb"), ("LMB", "mouse_left", "xbox_rt"),
            ("RMB", "mouse_right", "xbox_lt"), ("ENTER", "keyboard_enter", "xbox_button_a"),
            // The controls on the blackboard.
            ("MOVE", "keyboard_w keyboard_a keyboard_s keyboard_d", "xbox_stick_l"), ("RUN", "keyboard_shift", "xbox_stick_l_press"),
            ("CROUCH", "keyboard_c", "xbox_button_b"), ("JUMP", "keyboard_space", "xbox_button_a"),
            ("GADGET", "keyboard_1 keyboard_2 keyboard_3", "xbox_dpad_horizontal"), ("PAUSE", "keyboard_escape", "xbox_button_menu"),
        };

        public static TMP_SpriteAsset Icons()
        {
            var asset = AssetDatabase.LoadAssetAtPath<TMP_SpriteAsset>(IconsPath);
            if (asset == null) asset = CreateIcons();
            // The wide keys are drawn low in their picture, so their words are smaller than the letters of the other keys.
            foreach (TMP_SpriteCharacter key in asset.spriteCharacterTable)
                if (key.name is "keyboard_shift" or "keyboard_space") key.scale = 1.4f;
            EditorUtility.SetDirty(asset);
            return asset;
        }

        public static InputGlyphs LoadOrCreate()
        {
            var glyphs = AssetDatabase.LoadAssetAtPath<InputGlyphs>(GlyphsPath);
            bool isNew = glyphs == null;
            if (isNew) glyphs = ScriptableObject.CreateInstance<InputGlyphs>();
            var so = new SerializedObject(glyphs);
            if (!isNew && so.FindProperty("bindings").arraySize == Bindings.Length) return glyphs;
            so.FindProperty("icons").objectReferenceValue = Icons();
            SerializedProperty list = so.FindProperty("bindings");
            list.arraySize = Bindings.Length;
            for (int i = 0; i < Bindings.Length; i++)
            {
                SerializedProperty entry = list.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative("token").stringValue = Bindings[i].token;
                entry.FindPropertyRelative("keyboardIcon").stringValue = Bindings[i].keys;
                entry.FindPropertyRelative("gamepadIcon").stringValue = Bindings[i].pad;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            if (isNew)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(GlyphsPath));
                AssetDatabase.CreateAsset(glyphs, GlyphsPath);
            }
            AssetDatabase.SaveAssets();
            return glyphs;
        }

        private static TMP_SpriteAsset CreateIcons()
        {
            var sheet = AssetDatabase.LoadAssetAtPath<Texture2D>(SheetPath);
            string[] names = Directory.GetFiles(IconsFolder, "*.png").Select(Path.GetFileNameWithoutExtension).OrderBy(n => n, System.StringComparer.Ordinal).ToArray();
            var asset = ScriptableObject.CreateInstance<TMP_SpriteAsset>();
            AssetDatabase.CreateAsset(asset, IconsPath);
            var so = new SerializedObject(asset);
            so.FindProperty("m_Version").stringValue = "1.1.0"; // the current format; without it TextMeshPro converts the asset from the old one
            so.ApplyModifiedPropertiesWithoutUndo();
            asset.spriteSheet = sheet;

            for (int i = 0; i < names.Length; i++)
            {
                var place = new GlyphRect(i % PerRow * Cell, sheet.height - (i / PerRow + 1) * Cell, Cell, Cell);
                var glyph = new TMP_SpriteGlyph((uint)i, new GlyphMetrics(Cell, Cell, 0f, Cell * 0.8f, Cell), place, 1.3f, 0);
                asset.spriteGlyphTable.Add(glyph);
                asset.spriteCharacterTable.Add(new TMP_SpriteCharacter(0xFFFE, glyph) { name = names[i], scale = 1f });
            }
            asset.UpdateLookupTables();

            var material = new Material(Shader.Find("TextMeshPro/Sprite")) { name = "KeyIcons Material" };
            material.SetTexture(ShaderUtilities.ID_MainTex, sheet);
            asset.material = material;
            AssetDatabase.AddObjectToAsset(material, asset);
            EditorUtility.SetDirty(asset);
            AssetDatabase.SaveAssets();
            return asset;
        }
    }
}
