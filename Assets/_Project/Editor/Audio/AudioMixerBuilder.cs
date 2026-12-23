// Creates Audio/Mixer/AXIOM_Mixer.mixer: Master with three child groups (Music, SFX, Voice), and each group's
// volume exposed to scripts as MasterVolume, MusicVolume, SFXVolume and VoiceVolume (the settings sliders
// set these). Also creates the VolumeSettings asset that lists those four channels.
//
// Unity has no public API for building a mixer, so this calls the same internal editor class the Audio Mixer
// window uses (UnityEditor.Audio.AudioMixerController) through reflection. That is editor-only; the game itself
// only uses the public AudioMixer.SetFloat. If a future Unity renames those internals, the tool logs the manual
// steps instead.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Axiom.Audio;
using UnityEditor;
using UnityEngine;
using UnityEngine.Audio;
using Object = UnityEngine.Object;

namespace Axiom.EditorTools
{
    public static class AudioMixerBuilder
    {
        public const string MixerPath = "Assets/_Project/Audio/Mixer/AXIOM_Mixer.mixer";
        public const string VolumeSettingsPath = SoundLibraryBuilder.Folder + "/VolumeSettings.asset";
        private const string Master = "Master";
        private static readonly string[] ChildGroups = { "Music", "SFX", "Voice" };

        private const BindingFlags AnyMember = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;

        public static AudioMixer LoadOrCreateMixer()
        {
            var mixer = AssetDatabase.LoadAssetAtPath<AudioMixer>(MixerPath);
            if (mixer != null) return mixer;
            try
            {
                CreateMixer();
            }
            catch (Exception exception)
            {
                Exception cause = exception is TargetInvocationException { InnerException: not null } wrapped
                    ? wrapped.InnerException : exception;
                AssetDatabase.DeleteAsset(MixerPath); // no half-built mixer left behind
                Debug.LogError("[AXIOM] Could not build the mixer from code (" + cause + "). By hand: " +
                    "Assets > Create > Audio Mixer at " + MixerPath + ", add Music, SFX and Voice under Master, then " +
                    "right-click each group's Volume > Expose and rename them MasterVolume, MusicVolume, SFXVolume, VoiceVolume.");
                return null;
            }
            return AssetDatabase.LoadAssetAtPath<AudioMixer>(MixerPath);
        }

        public static AudioMixerGroup Group(AudioMixer mixer, string name) =>
            mixer.FindMatchingGroups(name).FirstOrDefault(group => group.name == name);

        // The four slider channels, in menu order. Music starts a bit lower so effects stay clear.
        public static VolumeSettings LoadOrCreateVolumeSettings(AudioMixer mixer)
        {
            if (!AssetDatabase.IsValidFolder(SoundLibraryBuilder.Folder))
                AssetDatabase.CreateFolder("Assets/_Project/Data", "Audio");
            var settings = EditorAssetUtils.LoadOrCreate<VolumeSettings>(VolumeSettingsPath);
            var so = new SerializedObject(settings);
            so.FindProperty("mixer").objectReferenceValue = mixer;
            SerializedProperty channels = so.FindProperty("channels");
            (string labelKey, string parameter, float volume)[] list =
            {
                ("settings.master", "MasterVolume", 1f), ("settings.music", "MusicVolume", 0.8f),
                ("settings.effects", "SFXVolume", 1f), ("settings.voice", "VoiceVolume", 1f),
            };
            channels.arraySize = list.Length;
            for (int i = 0; i < list.Length; i++)
            {
                SerializedProperty channel = channels.GetArrayElementAtIndex(i);
                channel.FindPropertyRelative("labelKey").stringValue = list[i].labelKey;
                channel.FindPropertyRelative("exposedParameter").stringValue = list[i].parameter;
                channel.FindPropertyRelative("defaultVolume").floatValue = list[i].volume;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();
            return settings;
        }

        private static void CreateMixer()
        {
            Type controllerType = typeof(AudioImporter).Assembly.GetType("UnityEditor.Audio.AudioMixerController", true);
            object controller = controllerType
                .GetMethod("CreateMixerControllerAtPath", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)
                .Invoke(null, new object[] { MixerPath });

            object master = controllerType.GetProperty("masterGroup", AnyMember).GetValue(controller);
            MethodInfo createGroup = controllerType.GetMethod("CreateNewGroup", AnyMember);
            MethodInfo addChild = controllerType.GetMethod("AddChildToParent", AnyMember);

            // Same steps as the "+" button in the Audio Mixer window's Groups list (minus its "add to the current
            // view" step: a fresh mixer has no views yet, and without views every group is shown anyway).
            var exposed = new List<(object group, string name)> { (master, Master + "Volume") };
            foreach (string name in ChildGroups)
            {
                object group = createGroup.Invoke(controller, new object[] { name, false });
                addChild.Invoke(controller, new[] { group, master });
                exposed.Add((group, name + "Volume"));
            }

            // Same as right-click Volume > "Expose ... to script", then renaming it in the Exposed Parameters list.
            PropertyInfo exposedProperty = controllerType.GetProperty("exposedParameters", AnyMember);
            Type parameterType = exposedProperty.PropertyType.GetElementType();
            Array parameters = Array.CreateInstance(parameterType, exposed.Count);
            for (int i = 0; i < exposed.Count; i++)
            {
                object volumeGuid = exposed[i].group.GetType().GetMethod("GetGUIDForVolume", AnyMember)
                    .Invoke(exposed[i].group, null);
                object parameter = Activator.CreateInstance(parameterType);
                parameterType.GetField("guid", AnyMember).SetValue(parameter, volumeGuid);
                parameterType.GetField("name", AnyMember).SetValue(parameter, exposed[i].name);
                parameters.SetValue(parameter, i);
            }
            exposedProperty.SetValue(controller, parameters);

            EditorUtility.SetDirty((Object)controller);
            AssetDatabase.SaveAssets();
            Debug.Log("[AXIOM] Created " + MixerPath + " (Master > Music, SFX, Voice; volumes exposed).");
        }
    }
}
