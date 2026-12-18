// Builds the Academy's URP Volume Profile (the GDD "Post-processing" section), kept deliberately subtle:
//   Tonemapping ACES, colour grading with steel-blue shadows and warm sepia highlights, Bloom only above
//   HDR 1.0 (so only lamps and the searchlight glow), a light vignette and a low film grain.
// SSAO is not here: it is a renderer feature on PC_Renderer and is already switched on.
// Values are re-applied every time the tool runs.
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Axiom.EditorTools
{
    public static class PostProcessProfileBuilder
    {
        public static VolumeProfile LoadOrCreate(string path)
        {
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, path);
            }

            Get<Tonemapping>(profile).mode.Override(TonemappingMode.ACES);

            var colour = Get<ColorAdjustments>(profile);
            colour.postExposure.Override(0.6f);
            colour.contrast.Override(12f);
            colour.saturation.Override(-12f);

            var split = Get<SplitToning>(profile);
            split.shadows.Override(new Color32(0x3A, 0x4A, 0x7A, 0xFF));
            split.highlights.Override(new Color32(0xD9, 0xB7, 0x6A, 0xFF));
            split.balance.Override(-15f);

            var bloom = Get<Bloom>(profile);
            bloom.threshold.Override(1.0f);
            bloom.intensity.Override(0.8f);
            bloom.scatter.Override(0.65f);
            bloom.highQualityFiltering.Override(true);

            var vignette = Get<Vignette>(profile);
            vignette.intensity.Override(0.28f);
            vignette.smoothness.Override(0.45f);
            vignette.color.Override(Color.black);

            var grain = Get<FilmGrain>(profile);
            grain.type.Override(FilmGrainLookup.Thin1);
            grain.intensity.Override(0.15f);
            grain.response.Override(0.8f);

            EditorUtility.SetDirty(profile);
            return profile;
        }

        // Volume components must be sub-assets of the profile, otherwise they are lost when Unity reloads.
        private static T Get<T>(VolumeProfile profile) where T : VolumeComponent
        {
            if (profile.TryGet(out T component)) return component;
            component = profile.Add<T>(true);
            component.name = typeof(T).Name;
            component.hideFlags = HideFlags.HideInInspector | HideFlags.HideInHierarchy;
            AssetDatabase.AddObjectToAsset(component, profile);
            return component;
        }
    }
}
