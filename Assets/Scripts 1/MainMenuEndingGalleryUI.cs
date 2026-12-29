using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Automatically builds and displays the Ending Gallery panel in MainMenuScene.
/// </summary>
public class MainMenuEndingGalleryUI : MonoBehaviour
{
    private GameObject galleryPanel;
    private Text headerText;
    private Text[] itemTexts;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void OnSceneLoadedInit()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
        SceneManager.sceneLoaded += HandleSceneLoaded;
        TryAttachToMainMenu();
    }

    private static void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        TryAttachToMainMenu();
    }

    private static void TryAttachToMainMenu()
    {
        bool isMainMenu = SceneManager.GetActiveScene().name == "MainMenuScene"
            || FindAnyObjectByType<MainMenu>() != null
            || FindAnyObjectByType<MainMenuController>() != null;

        if (!isMainMenu || FindAnyObjectByType<MainMenuEndingGalleryUI>() != null)
        {
            return;
        }

        GameObject host = new GameObject("EndingGalleryUI");
        host.AddComponent<MainMenuEndingGalleryUI>();
    }

    private void Start()
    {
        BuildUI();
        RefreshGallery();
    }

    private void BuildUI()
    {
        Canvas canvas = FindAnyObjectByType<Canvas>();
        if (canvas == null)
        {
            return;
        }

        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        // Floating/corner button on Main Menu to open Ending Gallery
        GameObject openBtnObj = new GameObject("EndingGalleryButton", typeof(RectTransform), typeof(Image), typeof(Button));
        openBtnObj.transform.SetParent(canvas.transform, false);
        RectTransform openRt = openBtnObj.GetComponent<RectTransform>();
        openRt.anchorMin = new Vector2(1f, 0f);
        openRt.anchorMax = new Vector2(1f, 0f);
        openRt.pivot = new Vector2(1f, 0f);
        openRt.anchoredPosition = new Vector2(-24f, 24f);
        openRt.sizeDelta = new Vector2(200f, 46f);

        openBtnObj.GetComponent<Image>().color = new Color(0.15f, 0.18f, 0.24f, 0.92f);
        Button openBtn = openBtnObj.GetComponent<Button>();
        openBtn.onClick.AddListener(OpenGallery);

        CreateText(openBtnObj.transform, font, "Daftar Ending", 18, TextAnchor.MiddleCenter, Color.white);

        // Modal Panel
        galleryPanel = new GameObject("EndingGalleryPanel", typeof(RectTransform), typeof(Image));
        galleryPanel.transform.SetParent(canvas.transform, false);
        RectTransform panelRt = galleryPanel.GetComponent<RectTransform>();
        panelRt.anchorMin = Vector2.zero;
        panelRt.anchorMax = Vector2.one;
        panelRt.offsetMin = Vector2.zero;
        panelRt.offsetMax = Vector2.zero;
        galleryPanel.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.82f);

        // Card container
        GameObject card = new GameObject("Card", typeof(RectTransform), typeof(Image));
        card.transform.SetParent(galleryPanel.transform, false);
        RectTransform cardRt = card.GetComponent<RectTransform>();
        cardRt.anchorMin = new Vector2(0.5f, 0.5f);
        cardRt.anchorMax = new Vector2(0.5f, 0.5f);
        cardRt.pivot = new Vector2(0.5f, 0.5f);
        cardRt.sizeDelta = new Vector2(640f, 460f);
        card.GetComponent<Image>().color = new Color(0.12f, 0.14f, 0.19f, 1f);

        // Header
        GameObject headerObj = new GameObject("Header", typeof(RectTransform));
        headerObj.transform.SetParent(card.transform, false);
        RectTransform headerRt = headerObj.GetComponent<RectTransform>();
        headerRt.anchorMin = new Vector2(0f, 1f);
        headerRt.anchorMax = new Vector2(1f, 1f);
        headerRt.pivot = new Vector2(0.5f, 1f);
        headerRt.anchoredPosition = new Vector2(0f, -18f);
        headerRt.sizeDelta = new Vector2(-40f, 40f);
        headerText = CreateText(headerObj.transform, font, "Daftar Ending", 22, TextAnchor.MiddleCenter, Color.white);

        // Ending items
        int count = EndingGalleryManager.AllEndings.Length;
        itemTexts = new Text[count];
        for (int i = 0; i < count; i++)
        {
            GameObject itemObj = new GameObject("EndingItem_" + i, typeof(RectTransform), typeof(Image));
            itemObj.transform.SetParent(card.transform, false);
            RectTransform itemRt = itemObj.GetComponent<RectTransform>();
            itemRt.anchorMin = new Vector2(0f, 1f);
            itemRt.anchorMax = new Vector2(1f, 1f);
            itemRt.pivot = new Vector2(0.5f, 1f);
            itemRt.anchoredPosition = new Vector2(0f, -72f - (i * 78f));
            itemRt.sizeDelta = new Vector2(-48f, 68f);
            itemObj.GetComponent<Image>().color = new Color(0.18f, 0.21f, 0.28f, 1f);

            itemTexts[i] = CreateText(itemObj.transform, font, "", 15, TextAnchor.MiddleLeft, Color.white);
            RectTransform txtRt = itemTexts[i].GetComponent<RectTransform>();
            txtRt.offsetMin = new Vector2(14f, 6f);
            txtRt.offsetMax = new Vector2(-14f, -6f);
        }

        // Close button
        GameObject closeBtnObj = new GameObject("CloseButton", typeof(RectTransform), typeof(Image), typeof(Button));
        closeBtnObj.transform.SetParent(card.transform, false);
        RectTransform closeRt = closeBtnObj.GetComponent<RectTransform>();
        closeRt.anchorMin = new Vector2(0.5f, 0f);
        closeRt.anchorMax = new Vector2(0.5f, 0f);
        closeRt.pivot = new Vector2(0.5f, 0f);
        closeRt.anchoredPosition = new Vector2(0f, 18f);
        closeRt.sizeDelta = new Vector2(160f, 40f);
        closeBtnObj.GetComponent<Image>().color = new Color(0.75f, 0.25f, 0.25f, 1f);
        closeBtnObj.GetComponent<Button>().onClick.AddListener(CloseGallery);
        CreateText(closeBtnObj.transform, font, "Tutup", 17, TextAnchor.MiddleCenter, Color.white);

        galleryPanel.SetActive(false);
    }

    public void OpenGallery()
    {
        RefreshGallery();
        if (galleryPanel != null)
        {
            galleryPanel.SetActive(true);
        }
    }

    public void CloseGallery()
    {
        if (galleryPanel != null)
        {
            galleryPanel.SetActive(false);
        }
    }

    private void RefreshGallery()
    {
        if (headerText != null)
        {
            headerText.text = $"Daftar Ending ({EndingGalleryManager.GetUnlockedCount()}/{EndingGalleryManager.AllEndings.Length} Terbuka)";
        }

        if (itemTexts == null)
        {
            return;
        }

        for (int i = 0; i < EndingGalleryManager.AllEndings.Length; i++)
        {
            EndingGalleryManager.EndingInfo info = EndingGalleryManager.AllEndings[i];
            bool unlocked = EndingGalleryManager.IsUnlocked(info.id);
            if (itemTexts[i] != null)
            {
                itemTexts[i].text = unlocked
                    ? $"[TERBUKA] {info.title}\n{info.description}"
                    : "[TERKUNCI] ???\nSelesaikan rute terkait untuk membuka ending ini.";
                itemTexts[i].color = unlocked ? new Color(0.85f, 1f, 0.85f, 1f) : new Color(0.65f, 0.65f, 0.7f, 1f);
            }
        }
    }

    private static Text CreateText(Transform parent, Font font, string content, int fontSize, TextAnchor alignment, Color color)
    {
        GameObject textObj = new GameObject("Text", typeof(RectTransform), typeof(Text));
        textObj.transform.SetParent(parent, false);
        RectTransform rt = textObj.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        Text text = textObj.GetComponent<Text>();
        text.font = font;
        text.text = content;
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.color = color;
        return text;
    }
}
