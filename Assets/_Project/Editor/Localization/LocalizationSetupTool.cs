// Edit-mode tool. Menu: AXIOM/Setup/30. Set Up Texts.
//   1. Data/Localization: TextTable (points to AXIOM_Texts.csv) and LanguageSettings, which every LocalizedText uses.
//   2. Runs the text check (TextCheck): unknown keys, unused keys, labels without a key, missing German texts.
// The labels themselves get their keys from the tools that build them (UiKit.LocalText). Step 15 runs this near its end.
using System.Linq;
using Axiom.Core;
using UnityEditor;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class LocalizationSetupTool
    {
        public const string TextFilePath = Folder + "/AXIOM_Texts.csv";
        private const string Folder = "Assets/_Project/Data/Localization";
        private const string SettingsPath = Folder + "/LanguageSettings.asset";

        [MenuItem("AXIOM/Setup/30. Set Up Texts")]
        public static void Run()
        {
            LanguageSettings settings = LoadOrCreateSettings();
            settings.Table.Reload();
            Debug.Log($"[AXIOM] Texts: {settings.Table.Entries.Count} in {TextFilePath}.");
            TextCheck.Run();
        }

        public static LanguageSettings LoadOrCreateSettings()
        {
            var settings = AssetDatabase.LoadAssetAtPath<LanguageSettings>(SettingsPath);
            if (settings != null && settings.Table != null) return settings;
            var table = EditorAssetUtils.LoadOrCreate<TextTable>(Folder + "/TextTable.asset");
            EditorAssetUtils.Wire(table, ("file", AssetDatabase.LoadAssetAtPath<TextAsset>(TextFilePath)));
            settings = EditorAssetUtils.LoadOrCreate<LanguageSettings>(SettingsPath);
            EditorAssetUtils.Wire(settings, ("table", table));
            AssetDatabase.SaveAssets();
            return settings;
        }
    }

    // When the text file was saved in Excel, the table reads it again; in Play mode the texts on the screen change at once.
    public class TextFileWatcher : AssetPostprocessor
    {
        private static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom)
        {
            if (!imported.Contains(LocalizationSetupTool.TextFilePath)) return;
            LanguageSettings settings = LocalizationSetupTool.LoadOrCreateSettings();
            settings.Table.Reload();
            if (Application.isPlaying) settings.Select(settings.Current);
        }
    }
}
