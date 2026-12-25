// Edit-mode tool. Menu: AXIOM/Art/Capture Level Shots (all) and ... (Main Block), ... (Portraits) for a quick look at one part.
// Renders the open Academy scene from a few fixed viewpoints (the places a player will look at) into PNG files
// in <project>/Screenshots/LevelShots, with the scene's lights and post-processing. Used to review the level art
// without entering Play mode; the scene itself is not changed (the camera is temporary and never saved).
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Axiom.EditorTools
{
    public static class LevelShotsTool
    {
        private const int Width = 1280;
        private const int Height = 720;

        private static readonly (string name, Vector3 eye, Vector3 target)[] Shots =
        {
            ("01_Amphi_StageToTiers", new Vector3(0f, -0.8f, 1.5f), new Vector3(0f, -0.5f, 14f)),
            ("02_Amphi_WalkwayToStage", new Vector3(8f, 1.7f, 18.5f), new Vector3(0f, -2f, 3f)),
            ("03_Courtyard_FromWestGate", new Vector3(-18f, 1.7f, 40f), new Vector3(10f, 2f, 44f)),
            ("04_Courtyard_Overview", new Vector3(-16f, 12f, 30f), new Vector3(14f, 0f, 46f)),
            ("05_Courtyard_WestArcade", new Vector3(-18f, 1.6f, 28f), new Vector3(-17f, 1.5f, 52f)),
            ("06_Courtyard_LibraryGate", new Vector3(4f, 1.7f, 44f), new Vector3(0f, 3f, 56f)),
            ("07_Courtyard_MainFacade", new Vector3(8f, 2f, 48f), new Vector3(2f, 7f, 26.5f)),
            ("07b_Courtyard_ClockTower", new Vector3(14f, 2f, 30f), new Vector3(32f, 9f, 44f)),
            ("07c_GrandCorridor", new Vector3(28f, 1.7f, 23.5f), new Vector3(-30f, 1.7f, 23.5f)),
            ("07c2_GrandCorridor_SouthWall", new Vector3(-13f, 1.7f, 25.6f), new Vector3(-24f, 1.4f, 20.4f)),
            ("07d_EastCorridor", new Vector3(13.4f, 1.7f, 16f), new Vector3(15f, 1.4f, -12f)),
            ("07e_Dormitory", new Vector3(11.7f, 1.9f, -2.6f), new Vector3(5.5f, 0.8f, -6.5f)),
            ("07e2_Dormitory_Wardrobe", new Vector3(9f, 1.7f, -5.2f), new Vector3(5.5f, 1f, -2f)),
            ("07f_MeetingRoom", new Vector3(17.8f, 2.2f, 2.5f), new Vector3(27f, 1f, -5f)),
            ("07f2_MeetingRoom_Fire", new Vector3(22f, 1.8f, -9.5f), new Vector3(28.6f, 1.1f, 3.5f)),
            ("07j_LenzOffice", new Vector3(17.5f, 1.8f, 14f), new Vector3(24.5f, 1f, 17f)),
            ("07k_ValeOffice", new Vector3(17.5f, 1.8f, 6f), new Vector3(24.5f, 1f, 9f)),
            ("07g_Theatre_FromRim", new Vector3(-40f, 2.2f, 20f), new Vector3(-64f, -3f, 12f)),
            ("07h_Theatre_FromStage", new Vector3(-64f, -1.5f, 13f), new Vector3(-46f, -1f, 13f)),
            ("07i_ServiceWalk", new Vector3(20f, 1.7f, 124f), new Vector3(24f, 1.5f, 70f)),
            ("07l_Forest_FromCourtyard", new Vector3(-15f, 2.2f, 42f), new Vector3(-40f, 3f, 62f)),
            ("07m_City_FromCourtyard", new Vector3(20f, 2.4f, 31f), new Vector3(60f, 2f, 42f)),
            ("07n_City_FromServiceWalk", new Vector3(21f, 2.2f, 74f), new Vector3(60f, 0f, 96f)),
            ("07o_ServiceWalk_Post", new Vector3(22f, 1.9f, 101f), new Vector3(22f, 1.2f, 84f)),
            ("07p_City_FromTowerRoof", new Vector3(37f, 14f, 38f), new Vector3(110f, 2f, 60f)),
            ("07q_Forest_FromTheatre", new Vector3(-47f, 2.2f, 34f), new Vector3(-80f, 2f, 20f)),
            ("42_Board_FromLuciansDesk", new Vector3(-5.5f, 0.15f, 11f), new Vector3(-1f, 0.4f, 0f)),
            ("42_Board_Close", new Vector3(0f, 0.3f, 5f), new Vector3(0f, 0.45f, 0f)),
            ("42_Flags_FromWestGate", new Vector3(-15.5f, 1.7f, 40.5f), new Vector3(8.5f, 5f, 53f)),
            ("42_Flags_FromFountain", new Vector3(3f, 1.7f, 43f), new Vector3(9f, 4.6f, 53f)),
            ("08_Library_FromEntrance", new Vector3(0f, 1.7f, 58.5f), new Vector3(0f, 2f, 80f)),
            ("09_Library_FromWestGallery", new Vector3(-13.5f, 5.7f, 68f), new Vector3(4f, 1f, 76f)),
            ("10_Library_ShelfLane", new Vector3(-7f, 1.6f, 64.2f), new Vector3(-7f, 1.2f, 80f)),
            ("11_Library_NorthGallery", new Vector3(11f, 5.7f, 82.5f), new Vector3(-12f, 4.5f, 82f)),
            ("12_Library_ArchiveDoor", new Vector3(-6f, 1.7f, 79f), new Vector3(-10f, 1.5f, 84.5f)),
            ("13_Archive_Stacks", new Vector3(-14f, 1.7f, 86f), new Vector3(10f, 1.2f, 95f)),
            ("14_Lab_FromEntrance", new Vector3(10f, 1.7f, 98.5f), new Vector3(0f, 1.5f, 114f)),
            ("15_Lab_FuseBoxSide", new Vector3(12f, 2.2f, 116f), new Vector3(-7f, 1.2f, 106f)),
            ("16_Lab_PanelDoor", new Vector3(4f, 1.7f, 108f), new Vector3(4f, 1.6f, 119f)),
            ("17_Capacitor_Hall", new Vector3(-2.5f, 2f, 121f), new Vector3(5f, 3f, 129f)),
            ("18_Tower_FromDoor", TowerBuilder.W(new Vector3(4f, 1.7f, 134.5f)), TowerBuilder.W(new Vector3(4f, 8f, 149f))),
            ("19_Tower_Gallery", TowerBuilder.W(new Vector3(10f, 5.7f, 135f)), TowerBuilder.W(new Vector3(0f, 5f, 147f))),
            ("20_Tower_Roof", TowerBuilder.W(new Vector3(-2f, 14f, 135f)), TowerBuilder.W(new Vector3(10f, 12.5f, 148f))),
            ("21_AXIOM_Front", new Vector3(-5.5f, 0.8f, 9.7f), new Vector3(-5.5f, 0.55f, 11.2f)),
            ("22_AXIOM_Back", new Vector3(-4.6f, 1.1f, 12.9f), new Vector3(-5.5f, 0.3f, 11.2f)),
        };

        // Portraits of characters where they stand in the level (positions depend on their routes): front and back.
        private static readonly (string npc, string label)[] Portraits =
        {
            ("Guard_Library_Hall", "23_Guard"), ("Civilians/Student_Library_Desk", "25_StudentA"),
            ("Civilians/Student_Library_Shelves", "26_StudentB"), ("Civilians/Janitor_Library", "27_Janitor"),
            ("Civilians/Clara", "24_Clara"), ("Civilians/Prof_Vale", "28_Vale"), ("Civilians/Prof_Hale", "28_Hale"),
            ("Civilians/Prof_Marsh", "28_Marsh"), ("Guard_GrandCorridor", "23_GuardLantern"), ("Guard_Theatre", "23_GuardLantern2"), ("Guard_Courtyard_A", "23_GuardGreatcoat"),
            (GuardSetupTool.MeetingOfficerName, "23_Officer"),
        };

        private static IEnumerable<(string, Vector3, Vector3)> CharacterShots()
        {
            Transform npcs = EditorAssetUtils.FindOrCreateRoot("NPCs").transform;
            foreach ((string npc, string label) in Portraits)
            {
                Transform t = npcs.Find(npc);
                if (t == null) continue;
                Vector3 chest = t.position + Vector3.up * 1.3f;
                yield return ($"{label}_Front", chest + t.forward * 1.9f + Vector3.up * 0.2f, chest);
                yield return ($"{label}_Back", chest - t.forward * 1.9f + t.right * 0.8f + Vector3.up * 0.3f, chest);
            }
        }

        [MenuItem("AXIOM/Art/Capture Level Shots")]
        public static void Run() => Capture(string.Empty);

        [MenuItem("AXIOM/Art/Capture Level Shots (Board and Flags)")]
        public static void RunBoardAndFlags() => Capture("42_");

        // Only the main block, the theatre and the Courtyard's new parts (07...): a few seconds instead of the full set.
        [MenuItem("AXIOM/Art/Capture Level Shots (Main Block)")]
        public static void RunMainBlock() => Capture("07");

        // The characters where they stand; in Play mode also their poses, and what a knocked-out or stunned guard looks like.
        [MenuItem("AXIOM/Art/Capture Level Shots (Portraits)")]
        public static void RunPortraits() => Capture("2");

        private static void Capture(string prefix) => Capture(Shots.Concat(CharacterShots()).Where(s => s.Item1.StartsWith(prefix)).ToArray());

        // Also used by the checks in Play mode (GuardWeaponCheck). Names that end in _Front or _Back get a soft light.
        internal static void Capture(params (string name, Vector3 eye, Vector3 look)[] shots) => Capture(60f, shots);

        internal static void Capture(float fieldOfView, params (string name, Vector3 eye, Vector3 look)[] shots)
        {
            Camera source = Camera.main;
            string folder = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Screenshots", "LevelShots"));
            Directory.CreateDirectory(folder);

            var go = new GameObject("LevelShotCamera") { hideFlags = HideFlags.HideAndDontSave };
            var camera = go.AddComponent<Camera>();
            if (source != null) camera.CopyFrom(source);
            camera.fieldOfView = fieldOfView;
            camera.GetUniversalAdditionalCameraData().renderPostProcessing = true;
            var target = new RenderTexture(Width, Height, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 };
            var image = new Texture2D(Width, Height, TextureFormat.RGB24, false);
            camera.targetTexture = target;

            int saved = 0;
            try
            {
                // A soft light next to the camera, only for character portraits, so costumes read in the dark.
                var fill = go.AddComponent<Light>();
                fill.type = LightType.Point;
                fill.range = 6f;
                fill.intensity = 3f;
                fill.shadows = LightShadows.None;
                foreach (var (name, eye, look) in shots)
                {
                    saved++;
                    go.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(look - eye));
                    fill.enabled = name.EndsWith("_Front") || name.EndsWith("_Back");
                    camera.Render();
                    RenderTexture.active = target;
                    image.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
                    image.Apply();
                    File.WriteAllBytes(Path.Combine(folder, name + ".png"), image.EncodeToPNG());
                }
            }
            finally
            {
                RenderTexture.active = null;
                camera.targetTexture = null;
                Object.DestroyImmediate(go);
                Object.DestroyImmediate(target);
                Object.DestroyImmediate(image);
            }
            Debug.Log($"[AXIOM] {saved} level shots saved to {folder}");
        }
    }
}
