// Chooses the difficulty without the main menu. Menu: AXIOM/Debug/Difficulty/... (a tick marks the choice). It is the same
// saved choice as in the settings, so in Play it counts from the next checkpoint or restart. Editor-only.
using Axiom.Core;
using UnityEditor;

namespace Axiom.EditorTools
{
    public static class DifficultyDebugMenu
    {
        private const string Root = "AXIOM/Debug/Difficulty/";
        private const string SettingsPath = "Assets/_Project/Data/Difficulty/DifficultySettings.asset";

        public static DifficultySettings Settings => AssetDatabase.LoadAssetAtPath<DifficultySettings>(SettingsPath);

        [MenuItem(Root + "Easy")] private static void Easy() => Settings.Select(0);
        [MenuItem(Root + "Normal")] private static void Normal() => Settings.Select(1);
        [MenuItem(Root + "Hard")] private static void Hard() => Settings.Select(2);

        [MenuItem(Root + "Easy", true)] private static bool EasyTick() => Tick("Easy", 0);
        [MenuItem(Root + "Normal", true)] private static bool NormalTick() => Tick("Normal", 1);
        [MenuItem(Root + "Hard", true)] private static bool HardTick() => Tick("Hard", 2);

        private static bool Tick(string name, int level)
        {
            Menu.SetChecked(Root + name, Settings.SelectedIndex == level);
            return true;
        }
    }
}
