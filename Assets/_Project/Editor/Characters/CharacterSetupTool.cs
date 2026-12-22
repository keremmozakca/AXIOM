// Edit-mode tool. Menu: AXIOM/Setup/8. Build Animated Characters (Academy).
//   1. Applies the import settings (Humanoid body, Quaternius clips).
//   2. Builds the Animator Controllers AC_Player and AC_Guard.
//   3. Player: swaps the capsule for the animated body and adds PlayerAnimator, wired to the motor and stance.
//   4. Guards: runs "4. Place Guards" again; the guard prefab builder now uses the animated body and adds
//      NavAgentAnimator, and the two Courtyard guards are re-placed and re-wired.
// The scene is saved. Safe to run again. Tools 2 and 4 also use the animated body once this has run.
using Axiom.AI.Guard;
using Axiom.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class CharacterSetupTool
    {
        private const string AcademyScenePath = "Assets/_Project/Scenes/Academy.unity";
        private const string MovementSettingsPath = "Assets/_Project/Data/Player/PlayerMovementSettings.asset";
        private const string GuardProfilePath = "Assets/_Project/Data/Guards/GuardProfile_Concordat.asset";

        [MenuItem("AXIOM/Setup/8. Build Animated Characters (Academy)")]
        public static void Run()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (!CharacterAnimationImport.Run()) return;

            var movement = AssetDatabase.LoadAssetAtPath<PlayerMovementSettings>(MovementSettingsPath);
            var guardProfile = AssetDatabase.LoadAssetAtPath<GuardProfile>(GuardProfilePath);
            if (movement == null || guardProfile == null)
            {
                Debug.LogError("[AXIOM] Movement settings or guard profile missing. Run tools 2 and 4 first.");
                return;
            }
            if (!CharacterAnimatorBuilder.BuildAll(movement, guardProfile)) return;

            var scene = EditorSceneManager.OpenScene(AcademyScenePath, OpenSceneMode.Single);
            GameObject player = EditorAssetUtils.FindOrCreateRoot("Player");
            if (!ApplyPlayerBody(player)) return;
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);

            GuardSetupTool.Run(); // rebuilds the guard prefab with the animated body and saves the scene
            Debug.Log("[AXIOM] Animated characters built: player and Courtyard guards.");
        }

        // Swaps the player's capsule for the animated body. Also called by "2. Build Player and Camera".
        public static bool ApplyPlayerBody(GameObject player)
        {
            if (!player.TryGetComponent(out PlayerMotor motor) || !player.TryGetComponent(out PlayerStance stance))
            {
                Debug.LogError("[AXIOM] Player is missing. Run 'AXIOM/Setup/2. Build Player and Camera' first.");
                return false;
            }

            Animator animator = CharacterModelKit.AddModel(player.transform, CharacterModelKit.Player,
                LayerMask.NameToLayer("Player"));
            if (animator == null) return false;
            CostumeLooks.DressAxiom(animator); // mask, cloak, collar, buttons (ROADMAP 3.1)
            CostumeLooks.DressLucian(animator); // academy uniform until the mask (REDESIGN_PLAN §8.1)
            CostumeLooks.WireCostumeSwitch(EditorAssetUtils.FindOrCreateRoot("Player"), animator);

            Transform placeholder = player.transform.Find("PlaceholderBody");
            if (placeholder != null) Object.DestroyImmediate(placeholder.gameObject);
            EditorAssetUtils.Wire(stance, ("placeholderBody", null)); // the crouch pose now comes from the animation

            var playerAnimator = EditorAssetUtils.GetOrAdd<PlayerAnimator>(player);
            EditorAssetUtils.Wire(playerAnimator, ("animator", animator), ("motor", motor), ("stance", stance));
            return true;
        }
    }
}
