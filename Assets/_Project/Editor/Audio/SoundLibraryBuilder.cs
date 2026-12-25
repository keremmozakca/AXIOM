// Creates the SoundSet assets (Data/Audio) from the clips in Audio/SFX and sets the clips' import options
// (mono, decompressed on load: short 3D effects). Each Set call below is one line of "which files, how loud,
// how far it carries", so the whole sound design is readable in one place. Running it again re-applies them.
using System.Linq;
using Axiom.Audio;
using UnityEditor;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class SoundLibraryBuilder
    {
        public const string Folder = "Assets/_Project/Data/Audio";
        public const string PlayerFootstepPath = Folder + "/SS_Footstep_Player.asset";
        public const string GuardFootstepPath = Folder + "/SS_Footstep_Guard.asset";
        private const string SfxFolder = "Assets/_Project/Audio/SFX";

        public struct Library
        {
            public SoundSet PlayerFootstep, GuardFootstep, Landing, Resonator, Glass, Gunshot,
                TakedownPunch, TakedownBody, PlayerHurt, Drag;
        }

        public static Library Build()
        {
            if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets/_Project/Data", "Audio");
            SetImportOptions();

            var library = new Library
            {
                //                      asset name,          files (folder/prefix),            vol,  pitch,        min, max
                PlayerFootstep = Set("SS_Footstep_Player", "Footsteps/footstep_concrete_", 0.7f, 0.95f, 1.05f, 1f, 20f),
                GuardFootstep = Set("SS_Footstep_Guard", "Footsteps/footstep0", 0.8f, 0.85f, 0.95f, 1.5f, 25f),
                Landing = Set("SS_Landing", "Impacts/impactSoft_medium_", 0.8f, 0.9f, 1.0f, 1f, 20f),
                Resonator = Set("SS_Resonator", "Gadgets/impactBell_heavy_", 1f, 1.0f, 1.08f, 2f, 40f),
                Glass = Set("SS_Glass", "Impacts/impactGlass_medium_", 0.9f, 0.95f, 1.05f, 1.5f, 30f),
                Gunshot = Set("SS_Gunshot", "Combat/pistol_shot_", 1f, 0.95f, 1.05f, 3f, 70f),
                TakedownPunch = Set("SS_Takedown_Punch", "Combat/impactPunch_heavy_", 0.9f, 0.9f, 1.0f, 1f, 20f),
                TakedownBody = Set("SS_Takedown_Body", "Impacts/impactSoft_heavy_", 0.9f, 0.85f, 0.95f, 1f, 20f),
                PlayerHurt = Set("SS_PlayerHurt", "Combat/impactPunch_medium_", 0.8f, 0.95f, 1.05f, 2f, 10f),
                Drag = Set("SS_BodyDrag", "World/body_drag_", 0.8f, 0.92f, 1.08f, 1f, 12f),
            };
            AssetDatabase.SaveAssets();
            return library;
        }

        public static SoundSet Set(string name, string filePrefix, float volume, float minPitch, float maxPitch,
            float minDistance, float maxDistance)
        {
            var set = EditorAssetUtils.LoadOrCreate<SoundSet>($"{Folder}/{name}.asset");
            string folder = $"{SfxFolder}/{filePrefix.Substring(0, filePrefix.LastIndexOf('/'))}";
            string prefix = filePrefix.Substring(filePrefix.LastIndexOf('/') + 1);
            set.clips = AssetDatabase.FindAssets("t:AudioClip", new[] { folder })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(path => System.IO.Path.GetFileName(path).StartsWith(prefix))
                .OrderBy(path => path)
                .Select(AssetDatabase.LoadAssetAtPath<AudioClip>)
                .ToArray();
            if (set.clips.Length == 0) Debug.LogError($"[AXIOM] No clips found for {name} ({filePrefix}*).");
            set.volume = volume;
            set.pitchRange = new Vector2(minPitch, maxPitch);
            set.minDistance = minDistance;
            set.maxDistance = maxDistance;
            EditorUtility.SetDirty(set);
            return set;
        }

        // Short 3D effects: mono (3D sound ignores stereo anyway) and decompressed on load (no CPU cost per play).
        private static void SetImportOptions()
        {
            foreach (string guid in AssetDatabase.FindAssets("t:AudioClip", new[] { SfxFolder }))
            {
                var importer = (AudioImporter)AssetImporter.GetAtPath(AssetDatabase.GUIDToAssetPath(guid));
                AudioImporterSampleSettings settings = importer.defaultSampleSettings;
                if (importer.forceToMono && settings.loadType == AudioClipLoadType.DecompressOnLoad
                    && settings.compressionFormat == AudioCompressionFormat.Vorbis) continue;
                importer.forceToMono = true;
                settings.loadType = AudioClipLoadType.DecompressOnLoad;
                settings.compressionFormat = AudioCompressionFormat.Vorbis;
                settings.quality = 0.6f;
                importer.defaultSampleSettings = settings;
                importer.SaveAndReimport();
            }
        }
    }
}
