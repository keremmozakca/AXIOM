// Edit-mode tool for the ambient sound (ROADMAP Faz 4). Menu: AXIOM/Setup/24. Add Ambient Sound (Academy).
// The loops in Audio/Ambience are synthesised by Tools/Audio/synth_ambience.py (original, nothing to credit).
//   Zones (2D beds, AmbientZone fades them in and out as the player walks through):
//     Amphitheatre, Library, Laboratory, Grand Corridor, east wing : room tone
//     Courtyard, open-air theatre : night wind + crickets         Service Walk : wind + the far city
//     Clock Tower inside : muffled wind (low-pass)        Roof      : open wind
//   Point sources (3D, looping): the hum of each Tesla coil (under the lab's Powered lights, so it dies with the
//   power), a deeper hum on the capacitor (under its live visuals, so it dies when it blows), the tower clock tick.
// Run after steps 9 and 14 (step 15 runs it at the end). Saves Academy.unity. Safe to run again.
using Axiom.Audio;
using Axiom.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Audio;

namespace Axiom.EditorTools
{
    public static class AmbienceSetupTool
    {
        private const string AcademyScenePath = "Assets/_Project/Scenes/Academy.unity";
        private const string Folder = "Assets/_Project/Audio/Ambience/";

        [MenuItem("AXIOM/Setup/24. Add Ambient Sound (Academy)")]
        public static void Run()
        {
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.path != AcademyScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                scene = EditorSceneManager.OpenScene(AcademyScenePath, OpenSceneMode.Single);
            }
            AudioClip wind = Clip("AMB_Wind"), room = Clip("AMB_RoomTone"), hum = Clip("AMB_TeslaHum"),
                tick = Clip("AMB_ClockTick"), crickets = Clip("AMB_Crickets");
            if (wind == null || room == null || hum == null || tick == null || crickets == null)
            {
                Debug.LogError("[AXIOM] Ambient loops missing. Run: python Tools/Audio/synth_ambience.py");
                return;
            }
            AudioMixerGroup sfx = WorldPropsBuilder.SfxGroup();

            GameObject old = GameObject.Find("Ambience");
            if (old != null) Object.DestroyImmediate(old);
            Transform root = new GameObject("Ambience").transform;
            Zone(root, "Zone_Amphitheatre", room, 0.35f, new Vector3(0f, 1.5f, 10f), new Vector3(24.5f, 9f, 21f), sfx);
            Zone(root, "Zone_Courtyard_Wind", wind, 0.35f, new Vector3(12f, 4f, 41.4f), new Vector3(65f, 12f, 30f), sfx);
            Zone(root, "Zone_Courtyard_Crickets", crickets, 0.25f, new Vector3(12f, 4f, 41.4f), new Vector3(65f, 12f, 30f), sfx);
            // REDESIGN_PLAN areas: the main block's corridors and rooms, the open-air theatre, the Service Walk.
            Zone(root, "Zone_GrandCorridor", room, 0.3f, new Vector3(0f, 2.5f, 23.5f), new Vector3(65f, 6f, 6.5f), sfx, 0.95f);
            Zone(root, "Zone_EastWing", room, 0.3f, new Vector3(18f, 2.5f, 4f), new Vector3(28f, 6f, 32.5f), sfx, 0.95f);
            Zone(root, "Zone_Theatre_Wind", wind, 0.4f, new Vector3(-48f, 2f, 16f), new Vector3(56f, 14f, 64f), sfx);
            Zone(root, "Zone_Theatre_Crickets", crickets, 0.3f, new Vector3(-48f, 2f, 16f), new Vector3(56f, 14f, 64f), sfx);
            Zone(root, "Zone_ServiceWalk", wind, 0.4f, new Vector3(20.4f, 3f, 94.75f), new Vector3(16.5f, 8f, 77f), sfx);
            // The city in the valley (AMB_City): along the Service Walk and in the Courtyard's east part.
            AudioClip city = Clip("AMB_City");
            Zone(root, "Zone_City_ServiceWalk", city, 0.4f, new Vector3(20.4f, 3f, 94.75f), new Vector3(16.5f, 8f, 77f), sfx);
            Zone(root, "Zone_City_Courtyard", city, 0.3f, new Vector3(34f, 4f, 41.4f), new Vector3(21f, 12f, 30f), sfx);
            Zone(root, "Zone_Library", room, 0.4f, new Vector3(0f, 6f, 76.5f), new Vector3(33f, 14f, 41f), sfx, 0.85f);
            Zone(root, "Zone_Laboratory", room, 0.3f, new Vector3(4f, 6f, 115f), new Vector3(25f, 13f, 37f), sfx, 1.1f);
            AudioSource tower = Zone(root, "Zone_Tower", wind, 0.2f, TowerBuilder.W(new Vector3(4f, 5.6f, 141.5f)), new Vector3(17f, 11.7f, 17f), sfx);
            tower.gameObject.AddComponent<AudioLowPassFilter>().cutoffFrequency = 700f; // the wind heard through stone
            Zone(root, "Zone_Roof", wind, 0.55f, TowerBuilder.W(new Vector3(4f, 15.5f, 141.5f)), new Vector3(20f, 7f, 20f), sfx);

            Transform powered = GameObject.Find("Lighting/Zone4_Lab_Lights")?.transform.Find(LabLightsBuilder.PoweredName);
            if (powered != null)
            {
                Point(powered, "Hum_CoilW", hum, 0.55f, LabFurnitureBuilder.CoilWest + Vector3.up * 2f, 2f, 16f, 1f, sfx);
                Point(powered, "Hum_CoilE", hum, 0.55f, LabFurnitureBuilder.CoilEast + Vector3.up * 2f, 2f, 16f, 1.06f, sfx);
            }
            else Debug.LogWarning("[AXIOM] Lab Powered lights not found (run step 9): no coil hum.");
            var capacitor = Object.FindFirstObjectByType<CapacitorOverload>(FindObjectsInactive.Include);
            var live = capacitor != null ? new SerializedObject(capacitor).FindProperty("liveVisuals").objectReferenceValue as GameObject : null;
            if (live != null) Point(live.transform, "Hum_Capacitor", hum, 0.7f, live.transform.position + Vector3.up * 3f, 3f, 28f, 0.62f, sfx);
            else Debug.LogWarning("[AXIOM] Capacitor live visuals not found (run step 14): no capacitor hum.");
            Point(root, "ClockTick", tick, 0.8f, TowerBuilder.W(new Vector3(4f, 10f, 149.2f)), 3f, 30f, 1f, sfx);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[AXIOM] Ambient sound added: zone beds (room tone, wind, crickets, the far city), coil and capacitor hum, clock tick.");
        }

        private static AudioClip Clip(string name)
        {
            string path = Folder + name + ".wav";
            if (AssetImporter.GetAtPath(path) is AudioImporter importer && !importer.loadInBackground)
            {
                importer.loadInBackground = true;
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
        }

        private static AudioSource Zone(Transform root, string name, AudioClip clip, float volume, Vector3 centre, Vector3 size,
            AudioMixerGroup output, float pitch = 1f)
        {
            var go = new GameObject(name);
            go.transform.SetParent(root, false);
            go.transform.position = centre;
            var box = go.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = size;
            // A kinematic body makes the trigger report the player even when they start inside it and stand still.
            var body = go.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
            AudioSource source = Loop(go, clip, output, pitch);
            source.spatialBlend = 0f;
            source.playOnAwake = false;
            var zone = go.AddComponent<AmbientZone>();
            EditorAssetUtils.Wire(zone, ("source", source));
            EditorAssetUtils.SetFloat(zone, "volume", volume);
            EditorAssetUtils.SetInt(zone, "playerLayers", LayerMask.GetMask("Player"));
            return source;
        }

        private static void Point(Transform parent, string name, AudioClip clip, float volume, Vector3 position,
            float minDistance, float maxDistance, float pitch, AudioMixerGroup output)
        {
            Transform old = parent.Find(name);
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = position;
            AudioSource source = AudioSetupTool.Configure3D(Loop(go, clip, output, pitch), output);
            source.playOnAwake = true;
            source.volume = volume;
            source.minDistance = minDistance;
            source.maxDistance = maxDistance;
        }

        private static AudioSource Loop(GameObject go, AudioClip clip, AudioMixerGroup output, float pitch)
        {
            var source = go.AddComponent<AudioSource>();
            source.clip = clip;
            source.loop = true;
            source.pitch = pitch;
            source.outputAudioMixerGroup = output;
            source.dopplerLevel = 0f;
            return source;
        }
    }
}
