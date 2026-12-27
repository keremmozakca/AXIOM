// PLAYER SCRIPTS CHECK — do the game's scripts compile for a Windows build, without the Editor? Menu: AXIOM/Debug/Check Player Scripts
// (edit mode, under a minute). It builds nothing that can be played: the result goes to Temp and is thrown away.
using UnityEditor;
using UnityEditor.Build.Player;

namespace Axiom.EditorTools
{
    public static class PlayerScriptsCheck
    {
        [MenuItem("AXIOM/Debug/Check Player Scripts")]
        private static void Run()
        {
            var settings = new ScriptCompilationSettings { target = BuildTarget.StandaloneWindows64, group = BuildTargetGroup.Standalone };
            ScriptCompilationResult result = PlayerBuildInterface.CompilePlayerScripts(settings, "Temp/PlayerScriptsCheck");
            int count = result.assemblies != null ? result.assemblies.Count : 0;
            PlayCheck.Report("the scripts compile for a build", count > 0, $"{count} assemblies");
        }

        [MenuItem("AXIOM/Debug/Check Player Scripts", true)]
        private static bool OnlyInEditMode() => !EditorApplication.isPlaying;
    }
}
