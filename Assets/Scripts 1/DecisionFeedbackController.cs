using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Yarn.Unity;

/// <summary>
/// Provides audio and subtle visual feedback when the player makes a dialogue choice.
/// </summary>
public class DecisionFeedbackController : DialoguePresenterBase
{
    [Header("Audio")]
    public AudioSource sfxSource;
    public AudioClip choiceSelectedClip;

    [Header("Visual Feedback")]
    public Image screenFlashOverlay;
    public Color flashColor = new Color(1f, 0.95f, 0.8f, 0.15f);
    public float flashDuration = 0.22f;

    private AudioClip generatedClickClip;
    private Coroutine flashRoutine;

    private void Awake()
    {
        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
        }
    }

    public override YarnTask OnDialogueStartedAsync()
    {
        return YarnTask.CompletedTask;
    }

    public override YarnTask OnDialogueCompleteAsync()
    {
        return YarnTask.CompletedTask;
    }

    public override async YarnTask<DialogueOption> RunOptionsAsync(DialogueOption[] dialogueOptions, LineCancellationToken cancellationToken)
    {
        // Let the primary OptionsPresenter handle the selection; we just listen for completion
        // and play feedback if this presenter is used alongside it, or trigger via PlayDecisionFeedback().
        await YarnTask.WaitUntilCanceled(cancellationToken.NextContentToken).SuppressCancellationThrow();
        return null;
    }

    /// <summary>
    /// Plays decision SFX and visual flash. Can be called from Yarn or UI buttons.
    /// </summary>
    [YarnCommand("decision_feedback")]
    public void PlayDecisionFeedback()
    {
        PlayChoiceSfx();
        TriggerVisualFlash();
    }

    public void PlayChoiceSfx()
    {
        if (sfxSource == null)
        {
            return;
        }

        AudioClip clip = choiceSelectedClip != null ? choiceSelectedClip : GetOrCreateClickClip();
        sfxSource.PlayOneShot(clip, GameSettings.SfxVolume);
    }

    public void TriggerVisualFlash()
    {
        if (screenFlashOverlay == null)
        {
            return;
        }

        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
        }

        flashRoutine = StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        screenFlashOverlay.color = flashColor;
        float elapsed = 0f;
        while (elapsed < flashDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / flashDuration);
            Color c = flashColor;
            c.a = Mathf.Lerp(flashColor.a, 0f, t);
            screenFlashOverlay.color = c;
            yield return null;
        }

        Color finalColor = flashColor;
        finalColor.a = 0f;
        screenFlashOverlay.color = finalColor;
        flashRoutine = null;
    }

    private AudioClip GetOrCreateClickClip()
    {
        if (generatedClickClip != null)
        {
            return generatedClickClip;
        }

        const int sampleRate = 44100;
        const float duration = 0.06f;
        int sampleCount = Mathf.CeilToInt(sampleRate * duration);
        float[] samples = new float[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        {
            float t = i / (float)sampleRate;
            float envelope = 1f - (i / (float)sampleCount);
            samples[i] = Mathf.Sin(2f * Mathf.PI * 520f * t) * envelope * 0.35f;
        }

        generatedClickClip = AudioClip.Create("DecisionClick", sampleCount, 1, sampleRate, false);
        generatedClickClip.SetData(samples, 0);
        return generatedClickClip;
    }
}
