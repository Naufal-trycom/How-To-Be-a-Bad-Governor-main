using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Automatically attaches a click SFX to all UI Buttons across scenes,
/// including dynamically spawned Yarn Spinner option buttons.
/// </summary>
public class AutoButtonSfx : MonoBehaviour
{
    private static AutoButtonSfx instance;
    private AudioSource sfxSource;
    private AudioClip clickClip;
    private readonly HashSet<int> hookedButtonIds = new HashSet<int>();
    private float nextScanTime;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Initialize()
    {
        if (instance != null)
        {
            return;
        }

        GameObject go = new GameObject("AutoButtonSfx");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<AutoButtonSfx>();
    }

    private void Awake()
    {
        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        clickClip = CreateClickClip();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        hookedButtonIds.Clear();
        HookAllButtons();
    }

    private void Update()
    {
        // Periodically scan for dynamically spawned buttons (e.g., Yarn dialogue options).
        if (Time.unscaledTime >= nextScanTime)
        {
            nextScanTime = Time.unscaledTime + 0.5f;
            HookAllButtons();
        }
    }

    private void HookAllButtons()
    {
        Button[] buttons = FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        for (int i = 0; i < buttons.Length; i++)
        {
            Button btn = buttons[i];
            if (btn == null)
            {
                continue;
            }

            int id = btn.GetInstanceID();
            if (hookedButtonIds.Add(id))
            {
                btn.onClick.AddListener(PlayClick);
            }
        }
    }

    public void PlayClick()
    {
        if (sfxSource != null && clickClip != null)
        {
            sfxSource.PlayOneShot(clickClip, GameSettings.SfxVolume);
        }
    }

    private static AudioClip CreateClickClip()
    {
        const int sampleRate = 44100;
        const float duration = 0.055f;
        int sampleCount = Mathf.CeilToInt(sampleRate * duration);
        float[] samples = new float[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        {
            float t = i / (float)sampleRate;
            float envelope = 1f - (i / (float)sampleCount);
            samples[i] = Mathf.Sin(2f * Mathf.PI * 560f * t) * envelope * 0.35f;
        }

        AudioClip clip = AudioClip.Create("AutoButtonClick", sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
