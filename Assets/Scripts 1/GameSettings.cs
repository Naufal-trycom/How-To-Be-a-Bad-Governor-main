using UnityEngine;

/// <summary>
/// Centralized persistent settings for audio, text speed, and display.
/// </summary>
public static class GameSettings
{
    private const string MasterVolumeKey = "Settings_MasterVolume";
    private const string BgmVolumeKey = "Settings_BgmVolume";
    private const string SfxVolumeKey = "Settings_SfxVolume";
    private const string TextSpeedKey = "Settings_TextSpeed";
    private const string FullscreenKey = "Settings_Fullscreen";

    public static float MasterVolume
    {
        get => PlayerPrefs.GetFloat(MasterVolumeKey, 1f);
        set
        {
            float clamped = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(MasterVolumeKey, clamped);
            AudioListener.volume = clamped;
        }
    }

    public static float BgmVolume
    {
        get => PlayerPrefs.GetFloat(BgmVolumeKey, 0.8f);
        set => PlayerPrefs.SetFloat(BgmVolumeKey, Mathf.Clamp01(value));
    }

    public static float SfxVolume
    {
        get => PlayerPrefs.GetFloat(SfxVolumeKey, 0.85f);
        set => PlayerPrefs.SetFloat(SfxVolumeKey, Mathf.Clamp01(value));
    }

    /// <summary>
    /// 0 = Normal, 1 = Fast, 2 = Instant.
    /// </summary>
    public static int TextSpeedIndex
    {
        get => PlayerPrefs.GetInt(TextSpeedKey, 0);
        set => PlayerPrefs.SetInt(TextSpeedKey, Mathf.Clamp(value, 0, 2));
    }

    public static bool Fullscreen
    {
        get => PlayerPrefs.GetInt(FullscreenKey, Screen.fullScreen ? 1 : 0) == 1;
        set
        {
            PlayerPrefs.SetInt(FullscreenKey, value ? 1 : 0);
            Screen.fullScreen = value;
        }
    }

    public static void ApplyAll()
    {
        AudioListener.volume = MasterVolume;
        Screen.fullScreen = Fullscreen;
    }

    public static void Save()
    {
        PlayerPrefs.Save();
    }
}
