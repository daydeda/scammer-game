using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public enum TimeOfDay { Morning, Afternoon, Evening, Night }

/// <summary>
/// Light and picture for the 3D scenes, set in code so every scene looks the same way without baking:
/// - the sun, sky and ambient light for the time of day (the bedroom window goes dark at night, lamps come on);
/// - a light post-process stack (ACES tone mapping, soft bloom, a touch of contrast and vignette);
/// - the graphics level from the menu: "ประหยัด" (Mobile pipeline: no SSAO, lower resolution) or "สวย" (PC pipeline).
/// Everything here is cheap enough for a MacBook's integrated GPU: one shadowed sun, at most two shadowed lamps,
/// no reflections, no real-time GI.
/// </summary>
public static class Atmosphere
{
    public const string QualityKey = "GraphicsQuality"; // 0 = save power, 1 = pretty
    static Volume volume;
    static ColorAdjustments color;
    static Vignette vignette;
    static Bloom bloom;
    static Material sky;

    public static bool Pretty => PlayerPrefs.GetInt(QualityKey, 1) == 1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Boot()
    {
        ApplyQuality();
        SceneManager.sceneLoaded += (scene, mode) => { if (mode == LoadSceneMode.Single) Setup(); };
    }

    public static void SetQuality(bool pretty)
    {
        PlayerPrefs.SetInt(QualityKey, pretty ? 1 : 0);
        PlayerPrefs.Save();
        ApplyQuality();
        Setup();
    }

    static void ApplyQuality()
    {
        Application.targetFrameRate = Pretty ? 60 : 30;
    }

    /// <summary>Post-processing on the main camera and a global volume, once per scene.</summary>
    static void Setup()
    {
        var cam = Camera.main;
        if (cam != null)
        {
            var data = cam.GetUniversalAdditionalCameraData();
            data.renderPostProcessing = true;
            data.SetRenderer(Pretty ? 0 : 1); // 1 = Mobile_Renderer (no SSAO), see PC_RPAsset's renderer list
            data.antialiasing = Pretty ? AntialiasingMode.SubpixelMorphologicalAntiAliasing : AntialiasingMode.FastApproximateAntialiasing;
            data.antialiasingQuality = AntialiasingQuality.Medium;
        }

        if (volume == null)
        {
            var go = new GameObject("Atmosphere Volume");
            volume = go.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 10f;
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            var tone = profile.Add<Tonemapping>(true);
            tone.mode.Override(TonemappingMode.ACES);
            bloom = profile.Add<Bloom>(true);
            bloom.threshold.Override(1.05f);
            bloom.intensity.Override(0.35f);
            bloom.scatter.Override(0.6f);
            bloom.highQualityFiltering.Override(false);
            color = profile.Add<ColorAdjustments>(true);
            color.postExposure.Override(0.35f);
            color.contrast.Override(10f);
            color.saturation.Override(8f);
            vignette = profile.Add<Vignette>(true);
            vignette.intensity.Override(0.22f);
            vignette.smoothness.Override(0.45f);
            volume.sharedProfile = profile;
        }
        bloom.active = Pretty;

        // A real sky instead of the default grey one.
        if (sky == null)
        {
            var shader = Shader.Find("Skybox/Procedural");
            if (shader != null)
            {
                sky = new Material(shader);
                sky.SetFloat("_SunSize", 0.035f);
                sky.SetFloat("_SunSizeConvergence", 6f);
            }
        }
        if (sky != null) RenderSettings.skybox = sky;

        foreach (var light in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
        {
            if (light.type == LightType.Directional) light.shadows = LightShadows.Soft;
            light.shadowBias = 0.05f;
            light.shadowNormalBias = 0.4f;
        }
    }

    /// <summary>Sets sun, sky, ambient light, fog and lamps for the time of day.</summary>
    public static void Apply(TimeOfDay time)
    {
        Setup();
        var sun = RenderSettings.sun;
        Color skyTop, horizon, ground, sunColor, fog;
        float sunIntensity, pitch, exposure, post;
        switch (time)
        {
            case TimeOfDay.Morning:
                sunColor = new Color(1f, 0.93f, 0.82f); sunIntensity = 1.35f; pitch = 32f;
                skyTop = new Color(0.62f, 0.74f, 0.92f); horizon = new Color(0.78f, 0.78f, 0.78f); ground = new Color(0.36f, 0.33f, 0.3f);
                fog = new Color(0.78f, 0.84f, 0.9f); exposure = 1.25f; post = 0.3f;
                break;
            case TimeOfDay.Afternoon:
                sunColor = new Color(1f, 0.9f, 0.76f); sunIntensity = 1.45f; pitch = 40f;
                skyTop = new Color(0.6f, 0.72f, 0.9f); horizon = new Color(0.8f, 0.76f, 0.7f); ground = new Color(0.36f, 0.32f, 0.28f);
                fog = new Color(0.82f, 0.84f, 0.86f); exposure = 1.3f; post = 0.3f;
                break;
            case TimeOfDay.Evening:
                sunColor = new Color(1f, 0.8f, 0.62f); sunIntensity = 1.2f; pitch = 14f;
                skyTop = new Color(0.52f, 0.56f, 0.7f); horizon = new Color(0.7f, 0.64f, 0.62f); ground = new Color(0.28f, 0.26f, 0.26f);
                fog = new Color(0.8f, 0.7f, 0.64f); exposure = 1.05f; post = 0.2f;
                break;
            default:
                sunColor = new Color(0.55f, 0.65f, 0.95f); sunIntensity = 0.12f; pitch = 50f;
                skyTop = new Color(0.08f, 0.1f, 0.18f); horizon = new Color(0.1f, 0.11f, 0.17f); ground = new Color(0.05f, 0.05f, 0.07f);
                fog = new Color(0.04f, 0.05f, 0.09f); exposure = 0.08f; post = 0.15f;
                break;
        }

        if (sun != null)
        {
            sun.color = sunColor;
            sun.intensity = sunIntensity;
            var angles = sun.transform.eulerAngles;
            sun.transform.rotation = Quaternion.Euler(pitch, angles.y, 0f);
        }
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = skyTop;
        RenderSettings.ambientEquatorColor = horizon;
        RenderSettings.ambientGroundColor = ground;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = fog;
        RenderSettings.fogStartDistance = 25f;
        RenderSettings.fogEndDistance = 120f;
        if (sky != null)
        {
            sky.SetFloat("_Exposure", exposure);
            sky.SetFloat("_AtmosphereThickness", time == TimeOfDay.Evening ? 1.6f : 1f);
            sky.SetColor("_SkyTint", time == TimeOfDay.Night ? new Color(0.2f, 0.25f, 0.4f) : new Color(0.5f, 0.55f, 0.65f));
            sky.SetColor("_GroundColor", ground);
        }
        if (color != null) color.postExposure.Override(post);
        if (vignette != null) vignette.intensity.Override(time == TimeOfDay.Night ? 0.32f : 0.22f);

        // Lamps (lights whose name starts with "Lamp") light up in the evening and at night.
        bool lampsOn = time == TimeOfDay.Night || time == TimeOfDay.Evening;
        foreach (var light in Object.FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (!light.name.StartsWith("Lamp")) continue;
            light.enabled = lampsOn;
            light.shadows = lampsOn && Pretty && light.name.Contains("Shadow") ? LightShadows.Soft : LightShadows.None;
        }
        foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
            if (r.name == "WindowNight") r.enabled = time == TimeOfDay.Night;
    }
}
