using UnityEngine;
using Yarn.Unity;

/// <summary>
/// Allows players to fast-forward through dialogue by holding Ctrl or toggling skip mode.
/// </summary>
public class DialogueSkipController : MonoBehaviour
{
    public DialogueRunner dialogueRunner;
    public float skipInterval = 0.08f;

    private bool isSkipToggled;
    private float nextSkipTime;

    public void ToggleSkip()
    {
        isSkipToggled = !isSkipToggled;
    }

    public void SetSkip(bool enabled)
    {
        isSkipToggled = enabled;
    }

    private void Update()
    {
        if (dialogueRunner == null || !dialogueRunner.IsDialogueRunning)
        {
            return;
        }

        bool holdingCtrl = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
        if (!holdingCtrl && !isSkipToggled)
        {
            return;
        }

        if (Time.unscaledTime >= nextSkipTime)
        {
            nextSkipTime = Time.unscaledTime + skipInterval;
            dialogueRunner.RequestNextLine();
        }
    }
}
