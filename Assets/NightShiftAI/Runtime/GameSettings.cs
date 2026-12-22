using UnityEngine;

/// <summary>
/// Persists player settings (volume, mouse sensitivity, fullscreen) via PlayerPrefs.
/// </summary>
public static class GameSettings
{
    private const string VolumeKey = "NightShift_MasterVolume";
    private const string SensitivityKey = "NightShift_MouseSensitivity";
    private const string FullscreenKey = "NightShift_Fullscreen";

    public static float MasterVolume
    {
        get => PlayerPrefs.GetFloat(VolumeKey, 0.85f);
        set
        {
            float clamped = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(VolumeKey, clamped);
            AudioListener.volume = clamped;
        }
    }

    public static float MouseSensitivity
    {
        get => PlayerPrefs.GetFloat(SensitivityKey, 1.0f);
        set => PlayerPrefs.SetFloat(SensitivityKey, Mathf.Clamp(value, 0.25f, 3.0f));
    }

    public static bool IsFullscreen
    {
        get => PlayerPrefs.GetInt(FullscreenKey, 1) == 1;
        set
        {
            PlayerPrefs.SetInt(FullscreenKey, value ? 1 : 0);
            Screen.fullScreen = value;
        }
    }

    public static void ApplyAll()
    {
        AudioListener.volume = MasterVolume;
        Screen.fullScreen = IsFullscreen;
    }
}
