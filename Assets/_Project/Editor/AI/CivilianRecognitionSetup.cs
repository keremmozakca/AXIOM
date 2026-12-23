// Part of setup step 17 (CivilianSetupTool), REDESIGN_PLAN §8.1/§8.3:
//   ProfessorProfile : a copy of the student profile for the professors: slower to grow suspicious (they are busy
//                      arguing) and they hide behind a guard or cower where they stand instead of running (large cower distance).
//   JanitorProfile   : a copy as well, but he reports to the guards.
//   Wire             : gives every civilian a MaskRecognition. Before the mask Lucian is a known student (the
//                      Classmate profile, no suspicion from seeing him); after it the civilian's own profile counts.
using Axiom.AI;
using Axiom.AI.Civilian;
using Axiom.Player;
using UnityEditor;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class CivilianRecognitionSetup
    {
        private const string ProfessorPath = "Assets/_Project/Data/Civilians/CivilianProfile_Professor.asset";
        private const string JanitorPath = "Assets/_Project/Data/Civilians/CivilianProfile_Janitor.asset";

        public static CivilianProfile ProfessorProfile(CivilianProfile student)
        {
            var professor = EditorAssetUtils.LoadOrCreate<CivilianProfile>(ProfessorPath);
            EditorUtility.CopySerialized(student, professor);
            professor.name = "CivilianProfile_Professor";
            professor.suspicionFillRate = student.suspicionFillRate * 0.55f;
            professor.role = CivilianRole.Professor;
            professor.walkSpeed = 1.1f;
            professor.cowerDistance = 15f;
            professor.cowerReleaseDistance = 18f; // must be larger than cowerDistance, or cowering ends at once
            EditorUtility.SetDirty(professor);
            AssetDatabase.SaveAssets();
            return professor;
        }

        public static CivilianProfile JanitorProfile(CivilianProfile student)
        {
            var janitor = EditorAssetUtils.LoadOrCreate<CivilianProfile>(JanitorPath);
            EditorUtility.CopySerialized(student, janitor);
            janitor.name = "CivilianProfile_Janitor";
            janitor.role = CivilianRole.Janitor;
            EditorUtility.SetDirty(janitor);
            AssetDatabase.SaveAssets();
            return janitor;
        }

        public static void Wire(Transform civilians, CivilianProfile classmate)
        {
            var costume = Object.FindFirstObjectByType<PlayerCostumeSwitch>(FindObjectsInactive.Include);
            if (costume == null)
            {
                Debug.LogWarning("[AXIOM] No PlayerCostumeSwitch on the player: run step 20, then step 17 again.");
                return;
            }
            foreach (Transform civilian in civilians)
            {
                var brain = civilian.GetComponent<CivilianBrain>();
                var meter = civilian.GetComponent<SuspicionMeter>();
                if (brain == null || meter == null) continue;
                var own = (CivilianProfile)new SerializedObject(brain).FindProperty("profile").objectReferenceValue;
                EditorAssetUtils.Wire(EditorAssetUtils.GetOrAdd<MaskRecognition>(civilian.gameObject),
                    ("costume", costume), ("meter", meter), ("unmaskedProfile", classmate), ("maskedProfile", own));
            }
        }
    }
}
