// Import settings for the character art, applied from code so every machine gets the same result:
//   - The base body (Quaternius Universal Base Characters, CC0) becomes a Humanoid: Unity builds an Avatar
//     from its bones, which lets any Humanoid clip play on it.
//   - The Quaternius Universal Animation Libraries 1 and 2 (CC0, the in-place versions) become Humanoid clips.
//     Only the clips the game uses are imported. "_Loop" clips loop, and root motion is baked into the pose,
//     because the CharacterController (player) and the NavMeshAgent (NPCs) do the moving, not the animation.
// Both libraries use the same skeleton as the body, so no retargeting work is needed.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class CharacterAnimationImport
    {
        public const string BaseModelPath = "Assets/_Project/Art/Models/Characters/Base/Superhero_Male_FullBody.fbx";
        public const string BodyNormalMapPath = "Assets/_Project/Art/Models/Characters/Base/Textures/T_Superhero_Male_Normal.png";
        public const string FemaleModelPath = "Assets/_Project/Art/Models/Characters/Base/Superhero_Female_FullBody.fbx";
        public const string FemaleNormalMapPath = "Assets/_Project/Art/Models/Characters/Base/Textures/T_Superhero_Female_Normal.png";
        private const string Ual1Path = "Assets/_Project/Art/Animations/Quaternius/UAL1_Standard.fbx";
        private const string Ual2Path = "Assets/_Project/Art/Animations/Quaternius/UAL2_Standard.fbx";

        // Clip names without the "Armature|" prefix. Some are for upcoming features (throw, pistol, hits, sitting).
        private static readonly string[] Ual1Clips =
        {
            "Idle_Loop", "Walk_Loop", "Jog_Fwd_Loop", "Sprint_Loop", "Crouch_Idle_Loop", "Crouch_Fwd_Loop",
            "Jump_Start", "Jump_Loop", "Jump_Land", "Pistol_Idle_Loop", "Pistol_Aim_Neutral", "Pistol_Shoot",
            "Pistol_Aim_Down", "Pistol_Aim_Up", "Sword_Idle", "Sword_Attack",
            "Hit_Chest", "Hit_Head", "Death01", "Interact", "Idle_Talking_Loop", "Sitting_Idle_Loop", "Punch_Cross",
            "Sitting_Enter", "Sitting_Exit",
        };

        private static readonly string[] Ual2Clips =
        {
            "OverhandThrow", "Melee_Hook", "Hit_Knockback", "Idle_FoldArms_Loop", "Idle_Lantern_Loop", "LayToIdle",
        };

        public static bool Run()
        {
            if (!ConfigureBaseModel(BaseModelPath) || !ConfigureBaseModel(FemaleModelPath)) return false;
            ConfigureNormalMap(BodyNormalMapPath);
            ConfigureNormalMap(FemaleNormalMapPath);
            return ConfigureClipLibrary(Ual1Path, Ual1Clips) && ConfigureClipLibrary(Ual2Path, Ual2Clips);
        }

        // The female body (R5) came later than the rest: set it up the first time a character needs it.
        public static void EnsureFemaleBody()
        {
            if (AssetImporter.GetAtPath(FemaleModelPath) is ModelImporter importer && importer.animationType != ModelImporterAnimationType.Human)
                ConfigureBaseModel(FemaleModelPath);
            ConfigureNormalMap(FemaleNormalMapPath);
        }

        // Finds an imported clip by name in either library. Returns null (and logs) if it is missing.
        public static AnimationClip LoadClip(string clipName)
        {
            foreach (string path in new[] { Ual1Path, Ual2Path })
            {
                AnimationClip clip = AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>()
                    .FirstOrDefault(c => c.name == clipName);
                if (clip != null) return clip;
            }
            Debug.LogError($"[AXIOM] Animation clip '{clipName}' not found in the Quaternius libraries.");
            return null;
        }

        private static bool ConfigureBaseModel(string path)
        {
            ModelImporter importer = GetModelImporter(path);
            if (importer == null) return false;
            importer.animationType = ModelImporterAnimationType.Human;
            importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            importer.importAnimation = false;
            importer.materialImportMode = ModelImporterMaterialImportMode.None; // our own URP materials are assigned
            importer.SaveAndReimport();
            return CheckAvatar(path);
        }

        private static bool ConfigureClipLibrary(string path, string[] wanted)
        {
            ModelImporter importer = GetModelImporter(path);
            if (importer == null) return false;

            // Switch to Humanoid first, so the default clip list below is built from Humanoid takes.
            importer.animationType = ModelImporterAnimationType.Human;
            importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            importer.importAnimation = true;
            importer.materialImportMode = ModelImporterMaterialImportMode.None;
            importer.SaveAndReimport();

            var clips = new List<ModelImporterClipAnimation>();
            foreach (ModelImporterClipAnimation clip in importer.defaultClipAnimations)
            {
                string clipName = clip.takeName.Substring(clip.takeName.LastIndexOf('|') + 1);
                if (Array.IndexOf(wanted, clipName) < 0) continue;
                clip.name = clipName;
                clip.loopTime = clipName.EndsWith("_Loop");
                // "Bake into pose" for rotation, height and position: the clip never moves the character.
                clip.lockRootRotation = true;
                clip.lockRootHeightY = true;
                clip.lockRootPositionXZ = true;
                clip.keepOriginalOrientation = true;
                clip.keepOriginalPositionY = true;
                clip.keepOriginalPositionXZ = true;
                clips.Add(clip);
            }

            if (clips.Count != wanted.Length)
            {
                IEnumerable<string> missing = wanted.Except(clips.Select(c => c.name));
                Debug.LogError($"[AXIOM] {path} is missing clips: {string.Join(", ", missing)}");
                return false;
            }

            importer.clipAnimations = clips.ToArray();
            importer.SaveAndReimport();
            return CheckAvatar(path);
        }

        private static void ConfigureNormalMap(string path)
        {
            if (AssetImporter.GetAtPath(path) is not TextureImporter importer) return;
            if (importer.textureType == TextureImporterType.NormalMap && importer.maxTextureSize == 2048) return;
            importer.textureType = TextureImporterType.NormalMap;
            importer.maxTextureSize = 2048;
            importer.SaveAndReimport();
        }

        private static ModelImporter GetModelImporter(string path)
        {
            if (AssetImporter.GetAtPath(path) is ModelImporter importer) return importer;
            Debug.LogError($"[AXIOM] Model not found at {path}. Copy the Quaternius files into the project first.");
            return null;
        }

        // Unity maps the bones to its Humanoid skeleton automatically; this checks that the mapping worked.
        private static bool CheckAvatar(string path)
        {
            Avatar avatar = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Avatar>().FirstOrDefault();
            if (avatar != null && avatar.isValid && avatar.isHuman) return true;
            Debug.LogError($"[AXIOM] {path} did not get a valid Humanoid avatar. Open its Rig tab and use Configure.");
            return false;
        }
    }
}
