// TEXT CHECK — finds texts that would stay English or show up as "#key". Menu: AXIOM/Debug/Check Texts (edit mode).
//   unknown  : a key in a script, scene, prefab or data asset that is not in AXIOM_Texts.csv;
//   unused   : a line of the file that nothing uses;
//   no key   : a label with words in Academy or MainMenu without a LocalizedText;
//   in code  : a script that writes words into a label itself;
//   German   : how many texts have no German yet, and the names of the first ones.
// Keys are found as text: fields whose name ends in "Key" in the YAML files, and "category.name" strings in Scripts.
// A string that is the beginning of a key counts too ("gadget.volta" uses gadget.volta.name, "quality." uses quality.low).
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Axiom.Core;
using Axiom.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Axiom.EditorTools
{
    public static class TextCheck
    {
        private const string Root = "Assets/_Project/";
        private const string MainMenuPath = Root + "Scenes/MainMenu.unity";
        private static readonly Regex YamlKey = new Regex(@"^[\s-]+\w*[kK]ey: ([a-z_]+(?:\.[a-z0-9_]+)+)\s*$", RegexOptions.Multiline);
        private static readonly Regex CodeKey = new Regex("\"([a-z_]+)(\\.[a-z0-9_.]*)\"");
        private static readonly Regex LabelText = new Regex("\\.text = [^;\n]*;"), Literal = new Regex("\"([^\"\n]*)\"");
        public static readonly Regex Words = new Regex("[A-Za-z]{2,}");

        [MenuItem("AXIOM/Debug/Check Texts")]
        public static void Run()
        {
            IReadOnlyDictionary<string, TextTable.Entry> table = LocalizationSetupTool.LoadOrCreateSettings().Table.Entries;
            var categories = new HashSet<string>(table.Keys.Select(k => k.Split('.')[0]));
            var used = new HashSet<string>();
            var inCode = new List<string>();
            foreach (string path in Files("Data", "*.asset").Concat(Files("Data", "*.playable")).Concat(Files("Prefabs", "*.prefab")).Concat(Files("Scenes", "*.unity")))
                foreach (Match match in YamlKey.Matches(File.ReadAllText(path))) used.Add(match.Groups[1].Value);
            foreach (string path in Files("Scripts", "*.cs"))
            {
                string code = Regex.Replace(File.ReadAllText(path), "//.*|\\[Tooltip\\(.*", "");
                foreach (Match match in CodeKey.Matches(code))
                    if (categories.Contains(match.Groups[1].Value)) used.Add(match.Groups[1].Value + match.Groups[2].Value);
                if (WritesWords(code)) inCode.Add(Path.GetFileName(path));
            }

            Report("unknown keys", used.Where(u => !table.Keys.Any(k => Uses(u, k))));
            Report("unused keys", table.Keys.Where(k => !used.Any(u => Uses(u, k))));
            Report("empty English texts", table.Where(e => e.Value.English.Length == 0).Select(e => e.Key));
            Report("labels without a key", LabelsWithoutKey());
            Report("scripts that write words themselves", inCode);
            List<string> german = table.Where(e => e.Value.German.Length == 0).Select(e => e.Key).ToList();
            Debug.Log($"[TEXT] German: {table.Count - german.Count} of {table.Count} texts are translated." +
                      (german.Count > 0 ? $" Missing: {string.Join(", ", german.Take(10))}{(german.Count > 10 ? " ..." : "")}" : ""));
        }

        // label.text = "Hello"; but not label.text = $"{current} / {max}";
        private static bool WritesWords(string code) => LabelText.Matches(code).Any(line => Literal.Matches(line.Value)
            .Any(literal => Words.IsMatch(Regex.Replace(literal.Groups[1].Value, "\\{[^}]*\\}", ""))));

        // "gadget.volta" uses "gadget.volta.name"; "quality." uses "quality.low"; "gadget.vol" uses nothing.
        private static bool Uses(string text, string key) =>
            key == text || key.StartsWith(text) && (text.EndsWith(".") || key[text.Length] == '.');

        private static void Report(string what, IEnumerable<string> found)
        {
            List<string> list = found.OrderBy(f => f).ToList();
            string message = $"[TEXT] {what}: {(list.Count == 0 ? "none" : string.Join(", ", list))}";
            if (list.Count == 0) Debug.Log(message);
            else Debug.LogWarning(message);
        }

        private static IEnumerable<string> LabelsWithoutKey()
        {
            Scene menu = SceneManager.GetSceneByPath(MainMenuPath);
            bool opened = !menu.isLoaded && !Application.isPlaying;
            if (opened) menu = EditorSceneManager.OpenScene(MainMenuPath, OpenSceneMode.Additive);
            List<string> found = Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .Where(label => Words.IsMatch(label.text ?? "") && !label.TryGetComponent(out LocalizedText _))
                .Select(label => $"{label.gameObject.scene.name}/{label.transform.parent?.name}/{label.name} \"{label.text}\"").ToList();
            if (opened) EditorSceneManager.CloseScene(menu, true);
            return found;
        }

        private static string[] Files(string folder, string pattern) => Directory.GetFiles(Root + folder, pattern, SearchOption.AllDirectories);
    }
}
