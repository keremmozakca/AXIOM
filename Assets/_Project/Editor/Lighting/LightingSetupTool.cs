// Edit-mode tool: gives Academy.unity its night lighting and atmosphere, then saves the scene.
//   - Sky: the Poly Haven night HDRI as a cubemap skybox, tinted towards the palette's night blue.
//   - Ambient light: a three-colour gradient (sky / horizon / ground) so shadows stay blue, never black.
//   - Fog: exponential squared, night blue, so distance fades into the dark.
//   - Moonlight: the scene's directional light, cool blue, from the west (the west arcade stays in shadow).
//   - Post-processing: a global Volume (see PostProcessProfileBuilder), HDR colour grading on the URP asset,
//     post-processing switched on for the main camera.
//   - Zone lights: warm lamps on the way forward, red Concordat lights and the sweeping searchlight
//     (see ZoneLightsBuilder).
//   - Light and stealth: LightZones around the lamps, the player's light exposure and the searchlight's
//     detector (see LightGameplayBuilder).
// Everything lives under a "Lighting" root. Running the tool again re-applies these values, so hand-made
// Inspector changes to these objects are overwritten: copy good values back into this file.
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace Axiom.EditorTools
{
    public static class LightingSetupTool
    {
        private const string AcademyScenePath = "Assets/_Project/Scenes/Academy.unity";
        private const string SkyTexturePath = "Assets/_Project/Art/Textures/Sky/kloppenheim_02_puresky_2k.hdr";
        public const string LightingFolder = "Assets/_Project/Art/Lighting";
        private const string SkyMaterialPath = LightingFolder + "/M_Sky_Night.mat";

        // Palette "Gece" #1C2340 / #3A4A7A, kept dark so lamps and the searchlight carry the scene.
        private static readonly Color SkyTint = new Color32(0x6E, 0x7C, 0xB0, 0xFF);
        private static readonly Color AmbientSky = new Color32(0x5A, 0x6E, 0xA8, 0xFF);
        private static readonly Color AmbientEquator = new Color32(0x3A, 0x46, 0x70, 0xFF);
        private static readonly Color AmbientGround = new Color32(0x1A, 0x1C, 0x26, 0xFF);
        private static readonly Color FogColor = new Color32(0x1D, 0x28, 0x48, 0xFF);
        private static readonly Color MoonColor = new Color32(0xA4, 0xB6, 0xE8, 0xFF);

        private const float SkyExposure = 0.8f;
        private const float FogDensity = 0.0075f; // 0.018 before R4: only 4 % of the light came through 100 m, no city
        private const float MoonIntensity = 1.2f;
        private static readonly Vector3 MoonEuler = new Vector3(38f, 70f, 0f);

        [MenuItem("AXIOM/Setup/9. Build Lighting and Atmosphere (Academy)")]
        public static void Run()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Scene scene = SceneManager.GetActiveScene();
            if (scene.path != AcademyScenePath) scene = EditorSceneManager.OpenScene(AcademyScenePath, OpenSceneMode.Single);

            EnsureFolder(LightingFolder);
            Transform root = EditorAssetUtils.FindOrCreateRoot("Lighting").transform;

            Light moon = SetUpMoon(root);
            SetUpSkyAmbientAndFog(moon);
            SetUpPostProcessing(root);
            ZoneLightsBuilder.Build(root);
            LightGameplayBuilder.Build(root);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("[AXIOM] Night lighting, fog, post-processing and zone lights built.");
        }

        // Reuses the scene's existing directional light (renamed "Moonlight") instead of adding a second sun.
        private static Light SetUpMoon(Transform root)
        {
            Light moon = null;
            Transform existing = root.Find("Moonlight");
            if (existing != null) moon = existing.GetComponent<Light>();
            if (moon == null)
            {
                foreach (GameObject go in SceneManager.GetActiveScene().GetRootGameObjects())
                    if (go.name == "Directional Light" && go.TryGetComponent(out moon)) break;
            }
            if (moon == null) moon = new GameObject("Moonlight").AddComponent<Light>();

            moon.name = "Moonlight";
            moon.transform.SetParent(root, false);
            moon.transform.SetPositionAndRotation(new Vector3(0f, 30f, 30f), Quaternion.Euler(MoonEuler));
            moon.type = LightType.Directional;
            moon.lightmapBakeType = LightmapBakeType.Realtime;
            moon.color = MoonColor;
            moon.useColorTemperature = false;
            moon.intensity = MoonIntensity;
            moon.shadows = LightShadows.Soft;
            moon.shadowStrength = 0.85f;
            return moon;
        }

        private static void SetUpSkyAmbientAndFog(Light moon)
        {
            RenderSettings.skybox = LoadOrCreateSkyMaterial();
            RenderSettings.sun = moon;

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = AmbientSky;
            RenderSettings.ambientEquatorColor = AmbientEquator;
            RenderSettings.ambientGroundColor = AmbientGround;
            RenderSettings.ambientIntensity = 1f;

            RenderSettings.defaultReflectionMode = DefaultReflectionMode.Skybox;
            RenderSettings.reflectionIntensity = 0.5f;

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = FogColor;
            RenderSettings.fogDensity = FogDensity;
        }

        // The HDRI is imported as a cubemap so the same texture serves the skybox and the reflections.
        private static Material LoadOrCreateSkyMaterial()
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(SkyTexturePath);
            if (importer == null)
            {
                Debug.LogError($"[AXIOM] Sky HDRI missing at {SkyTexturePath}.");
                return RenderSettings.skybox;
            }
            if (importer.textureShape != TextureImporterShape.TextureCube)
            {
                importer.textureShape = TextureImporterShape.TextureCube;
                importer.generateCubemap = TextureImporterGenerateCubemap.AutoCubemap;
                importer.maxTextureSize = 2048;
                importer.SaveAndReimport();
            }

            var material = AssetDatabase.LoadAssetAtPath<Material>(SkyMaterialPath);
            if (material == null)
            {
                material = new Material(Shader.Find("Skybox/Cubemap"));
                AssetDatabase.CreateAsset(material, SkyMaterialPath);
            }
            material.SetTexture("_Tex", AssetDatabase.LoadAssetAtPath<Cubemap>(SkyTexturePath));
            material.SetColor("_Tint", SkyTint);
            material.SetFloat("_Exposure", SkyExposure);
            material.SetFloat("_Rotation", 0f);
            EditorUtility.SetDirty(material);
            return material;
        }

        private static void SetUpPostProcessing(Transform root)
        {
            // HDR grading keeps lamp highlights above 1.0, so Bloom catches only the lamps and ACES rolls them off.
            if (GraphicsSettings.defaultRenderPipeline is UniversalRenderPipelineAsset urp)
            {
                urp.colorGradingMode = ColorGradingMode.HighDynamicRange;
                EditorUtility.SetDirty(urp);
            }
            foreach (RenderPipelineAsset quality in QualitySettingsAssets())
            {
                if (quality is not UniversalRenderPipelineAsset asset) continue;
                asset.colorGradingMode = ColorGradingMode.HighDynamicRange;
                EditorUtility.SetDirty(asset);
            }

            Transform volumeTransform = EditorAssetUtils.FindOrCreateChild(root, "GlobalVolume");
            var volume = EditorAssetUtils.GetOrAdd<Volume>(volumeTransform.gameObject);
            volume.isGlobal = true;
            volume.priority = 0f;
            volume.sharedProfile = PostProcessProfileBuilder.LoadOrCreate(LightingFolder + "/VP_Academy_Night.asset");

            foreach (Camera camera in Object.FindObjectsByType<Camera>(FindObjectsSortMode.None))
            {
                if (!camera.CompareTag("MainCamera")) continue;
                camera.GetUniversalAdditionalCameraData().renderPostProcessing = true;
                EditorUtility.SetDirty(camera.gameObject);
            }
        }

        private static System.Collections.Generic.IEnumerable<RenderPipelineAsset> QualitySettingsAssets()
        {
            for (int i = 0; i < QualitySettings.count; i++)
            {
                RenderPipelineAsset asset = QualitySettings.GetRenderPipelineAssetAt(i);
                if (asset != null) yield return asset;
            }
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            int slash = path.LastIndexOf('/');
            AssetDatabase.CreateFolder(path.Substring(0, slash), path.Substring(slash + 1));
        }
    }
}
