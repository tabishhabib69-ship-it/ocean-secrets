using UnityEngine;
using UnityEngine.Rendering;

namespace OceanSecrets.Environment
{
    /// <summary>
    /// Switches fog, ambient light, skybox, sun and post-processing per camera
    /// depending on where that camera is: underwater, inside the dry station,
    /// in the airlock or above the water surface.
    /// Works in edit mode and play mode (uses RenderPipelineManager.beginCameraRendering).
    /// </summary>
    [ExecuteAlways]
    public class UnderwaterAtmosphereController : MonoBehaviour
    {
        [Header("Water")]
        public float waterLevel = 30f;
        [Tooltip("Depth (m below surface) at which the deep colours are fully reached.")]
        public float deepReference = 45f;

        [Header("Scene references")]
        public Light sun;
        public Volume underwaterVolume;
        public Volume dryVolume;
        public Material underwaterSky;
        public Material surfaceSky;

        [Header("Underwater fog (exp2)")]
        public Color shallowFogColor = new Color(0.10f, 0.52f, 0.60f);
        public Color deepFogColor = new Color(0.02f, 0.18f, 0.28f);
        public float shallowDensity = 0.016f;
        public float deepDensity = 0.026f;

        [Header("Dry interior (very light fog so the ocean seen through windows still looks like water)")]
        public float dryDensity = 0.006f;
        public Color dryAmbient = new Color(0.50f, 0.53f, 0.57f);

        [Header("Ambient / sun")]
        [Range(0f, 1f)] public float underwaterAmbientScale = 0.80f;
        public Color underwaterSunColor = new Color(0.55f, 0.85f, 0.95f);
        public float sunIntensityShallow = 1.8f;
        public float sunIntensityDeep = 1.0f;
        public Color surfaceSunColor = new Color(1f, 0.96f, 0.88f);
        public float surfaceSunIntensity = 1.4f;
        public Color surfaceAmbient = new Color(0.45f, 0.55f, 0.65f);

        [Header("Caustics animation (play mode)")]
        public Vector2 causticsDrift = new Vector2(0.6f, 0.35f);

        [Header("Runtime scaling (used by the camera tour for wide shots)")]
        [Range(0.05f, 2f)] public float densityMultiplier = 1f;
        float m_LastDensityMul = -1f;
        EnvironmentState m_LastState = (EnvironmentState)(-1);
        float m_LastDepthBucket = -999f;

        static readonly int TopId = Shader.PropertyToID("_TopColor");
        static readonly int HorizonId = Shader.PropertyToID("_HorizonColor");
        static readonly int BottomId = Shader.PropertyToID("_BottomColor");

        void OnEnable()
        {
            RenderPipelineManager.beginCameraRendering += OnBeginCamera;
        }

        void OnDisable()
        {
            RenderPipelineManager.beginCameraRendering -= OnBeginCamera;
        }

        void Update()
        {
            if (Application.isPlaying && sun != null && sun.cookie != null)
                sun.transform.position = new Vector3(Time.time * causticsDrift.x, 0f, Time.time * causticsDrift.y);
        }

        void OnBeginCamera(ScriptableRenderContext ctx, Camera cam)
        {
            if (cam == null) return;
            if (cam.cameraType == CameraType.Preview || cam.cameraType == CameraType.Reflection) return;

            Vector3 p = cam.transform.position;
            var state = EnvironmentZone.Evaluate(p, waterLevel);
            float depth = Mathf.Max(0f, waterLevel - p.y);
            float bucket = Mathf.Round(depth * 2f) * 0.5f;
            if (state == m_LastState && Mathf.Approximately(bucket, m_LastDepthBucket) && Mathf.Abs(densityMultiplier - m_LastDensityMul) < 0.01f) return;
            m_LastState = state;
            m_LastDepthBucket = bucket;
            m_LastDensityMul = densityMultiplier;
            Apply(state, depth);
        }

        /// <summary>The look saved into the scene file: the normal underwater look at seabed depth.</summary>
        public void ApplyUnderwaterDefaults()
        {
            Apply(EnvironmentState.Underwater, waterLevel - 2f);
            m_LastState = (EnvironmentState)(-1);
        }

        public void Apply(EnvironmentState state, float depth)
        {
            float t = Mathf.Clamp01(depth / Mathf.Max(0.01f, deepReference));
            Color fogCol = Color.Lerp(shallowFogColor, deepFogColor, t);

            switch (state)
            {
                case EnvironmentState.Underwater:
                    RenderSettings.fog = true;
                    RenderSettings.fogMode = FogMode.ExponentialSquared;
                    RenderSettings.fogDensity = Mathf.Lerp(shallowDensity, deepDensity, t) * densityMultiplier;
                    RenderSettings.fogColor = fogCol;
                    RenderSettings.ambientMode = AmbientMode.Flat;
                    RenderSettings.ambientLight = fogCol * underwaterAmbientScale;
                    SetSky(underwaterSky, fogCol);
                    SetSun(underwaterSunColor, Mathf.Lerp(sunIntensityShallow, sunIntensityDeep, t));
                    SetVolumes(1f, 0f);
                    break;

                case EnvironmentState.DryInterior:
                case EnvironmentState.Airlock:
                    // Interior is dry: almost no fog. NOTE: the fog MODE is never switched at run time
                    // (switching Linear <-> Exp2 inside beginCameraRendering leaves later frames fully fogged);
                    // only density and colour change.
                    RenderSettings.fog = true;
                    RenderSettings.fogMode = FogMode.ExponentialSquared;
                    RenderSettings.fogDensity = dryDensity * densityMultiplier;
                    RenderSettings.fogColor = Color.Lerp(shallowFogColor, deepFogColor, Mathf.Max(0.5f, t));
                    RenderSettings.ambientMode = AmbientMode.Flat;
                    RenderSettings.ambientLight = dryAmbient;
                    SetSky(underwaterSky, fogCol);
                    SetSun(underwaterSunColor, Mathf.Lerp(sunIntensityShallow, sunIntensityDeep, t));
                    SetVolumes(0f, 1f);
                    break;

                default: // AboveWater
                    RenderSettings.fog = true;
                    RenderSettings.fogMode = FogMode.ExponentialSquared;
                    RenderSettings.fogDensity = 0.0015f;
                    // (mode stays ExponentialSquared in every state, see note above)
                    RenderSettings.fogColor = new Color(0.62f, 0.78f, 0.88f);
                    RenderSettings.ambientMode = AmbientMode.Flat;
                    RenderSettings.ambientLight = surfaceAmbient;
                    SetSky(underwaterSky, fogCol, true);
                    SetSun(surfaceSunColor, surfaceSunIntensity);
                    SetVolumes(0f, 1f);
                    break;
            }
        }

        static readonly int AboveId = Shader.PropertyToID("_AboveWater");

        // The same skybox material is always assigned; the above/below look is switched with a
        // material float because changing RenderSettings.skybox only takes effect one frame late.
        void SetSky(Material sky, Color fogCol, bool aboveWater = false)
        {
            if (sky == null) return;
            sky.SetColor(HorizonId, fogCol);
            sky.SetColor(TopId, Color.Lerp(fogCol, underwaterSunColor, 0.30f));
            sky.SetColor(BottomId, fogCol * 0.45f);
            sky.SetFloat(AboveId, aboveWater ? 1f : 0f);
            if (RenderSettings.skybox != sky) RenderSettings.skybox = sky;
        }

        void SetSun(Color c, float intensity)
        {
            if (sun == null) return;
            sun.color = c;
            sun.intensity = intensity;
        }

        void SetVolumes(float underwater, float dry)
        {
            if (underwaterVolume != null) underwaterVolume.weight = underwater;
            if (dryVolume != null) dryVolume.weight = dry;
        }
    }
}
