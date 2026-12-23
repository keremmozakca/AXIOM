// TEXT TABLE — every text of the game, in English and German, found by a key such as "prompt.release_winch".
// The texts live in one file, Data/Localization/AXIOM_Texts.csv, so they can be read and corrected in Excel without opening
// Unity. One line per text: key ; english ; german ; note for the translator. "\n" in a text is a line break.
// The file is read once, when the first text is asked for. A German text that is still empty falls back to English.
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Axiom.Core
{
    public enum Language { English, German }

    [CreateAssetMenu(fileName = "TextTable", menuName = "AXIOM/Localization/Text Table")]
    public class TextTable : ScriptableObject
    {
        public readonly struct Entry
        {
            public readonly string English, German;

            public Entry(string english, string german)
            {
                English = english;
                German = german;
            }
        }

        [SerializeField] private TextAsset file;

        private Dictionary<string, Entry> entries;

        public IReadOnlyDictionary<string, Entry> Entries => entries ??= Read(file.text);

        // Read the file again (the Editor tools call it after the file was changed).
        public void Reload() => entries = null;

        public string Get(string key, Language language)
        {
            if (!Entries.TryGetValue(key, out Entry entry))
            {
                Debug.LogWarning($"[AXIOM] No text for the key '{key}' in {file.name}.");
                return $"#{key}";
            }
            return language == Language.German && entry.German.Length > 0 ? entry.German : entry.English;
        }

        private static Dictionary<string, Entry> Read(string csv)
        {
            var result = new Dictionary<string, Entry>();
            foreach (string line in csv.TrimStart('\uFEFF').Split('\n'))
            {
                List<string> cells = Split(line.TrimEnd('\r'));
                if (cells.Count < 2 || cells[0].Length == 0 || cells[0] == "key") continue; // empty line or the header
                if (!result.TryAdd(cells[0], new Entry(Clean(cells[1]), cells.Count > 2 ? Clean(cells[2]) : "")))
                    Debug.LogWarning($"[AXIOM] The key '{cells[0]}' is in the text file twice; the first one counts.");
            }
            return result;
        }

        private static string Clean(string cell) => cell.Replace("\\n", "\n");

        // Cells are separated by ';'. Excel puts a cell that contains ';' or '"' in quotes and doubles the quotes inside it.
        private static List<string> Split(string line)
        {
            var cells = new List<string>();
            var cell = new StringBuilder();
            bool quoted = false;
            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (c == '"' && quoted && i + 1 < line.Length && line[i + 1] == '"')
                {
                    cell.Append('"');
                    i++;
                }
                else if (c == '"') quoted = !quoted;
                else if (c == ';' && !quoted)
                {
                    cells.Add(cell.ToString());
                    cell.Clear();
                }
                else cell.Append(c);
            }
            cells.Add(cell.ToString());
            return cells;
        }
    }
}
