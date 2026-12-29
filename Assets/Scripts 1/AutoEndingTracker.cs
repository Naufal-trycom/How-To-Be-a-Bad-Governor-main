using UnityEngine;
using UnityEngine.SceneManagement;
using Yarn.Unity;

/// <summary>
/// Automatically tracks when the player enters an ending node in Yarn Spinner
/// and unlocks it in EndingGalleryManager without manual scene wiring.
/// </summary>
public class AutoEndingTracker : MonoBehaviour
{
    private static AutoEndingTracker instance;
    private DialogueRunner hookedRunner;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Initialize()
    {
        if (instance != null)
        {
            return;
        }

        GameObject go = new GameObject("AutoEndingTracker");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<AutoEndingTracker>();
    }

    private void Awake()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        TryHookDialogueRunner();
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        UnhookDialogueRunner();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        TryHookDialogueRunner();
    }

    private void Update()
    {
        if (hookedRunner == null)
        {
            TryHookDialogueRunner();
        }
    }

    private void TryHookDialogueRunner()
    {
        DialogueRunner runner = FindAnyObjectByType<DialogueRunner>();
        if (runner == null || runner == hookedRunner)
        {
            return;
        }

        UnhookDialogueRunner();
        hookedRunner = runner;
        hookedRunner.onNodeStart?.AddListener(OnNodeStarted);
    }

    private void UnhookDialogueRunner()
    {
        if (hookedRunner != null)
        {
            hookedRunner.onNodeStart?.RemoveListener(OnNodeStarted);
            hookedRunner = null;
        }
    }

    private void OnNodeStarted(string nodeName)
    {
        for (int i = 0; i < EndingGalleryManager.AllEndings.Length; i++)
        {
            if (EndingGalleryManager.AllEndings[i].id == nodeName)
            {
                EndingGalleryManager.UnlockEnding(nodeName);
                break;
            }
        }
    }
}
