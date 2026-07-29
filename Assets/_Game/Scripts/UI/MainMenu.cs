using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// Main menu controller. Creates a full UI procedurally.
/// Attach to an empty GameObject in the MainMenu scene.
/// </summary>
public class MainMenu : MonoBehaviour
{
    [Header("Scene Names")]
    [SerializeField]
    [Tooltip("Name of the character selection scene to load.")]
    private string gameSceneName = "CharacterSelection";

    private Canvas canvas;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 1f;
        BuildUI();
    }

    private void BuildUI()
    {
        DestroyCombatUI();
        DestroyOldEventSystem();

        GameObject canvasObj = new GameObject("MainMenuCanvas");
        canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasObj.AddComponent<GraphicRaycaster>();

        GameObject es = new GameObject("EventSystem");
        es.AddComponent<UnityEngine.EventSystems.EventSystem>();
        es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();

        // Background
        GameObject bg = CreateImage(canvasObj.transform, "Background",
            new Color(0.05f, 0.05f, 0.12f, 1f),
            Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        bg.GetComponent<Image>().raycastTarget = false;

        // Title
        GameObject titleObj = CreateText(canvasObj.transform, "Title",
            "BROKEN HALO", 60, new Color(0.9f, 0.85f, 0.6f),
            new Vector2(0.5f, 0.7f), new Vector2(0.5f, 0.5f), new Vector2(600, 80));

        // Subtitle
        CreateText(canvasObj.transform, "Subtitle",
            "Accion y Combate", 20, new Color(0.6f, 0.6f, 0.7f),
            new Vector2(0.5f, 0.62f), new Vector2(0.5f, 0.5f), new Vector2(400, 40));

        // Play button
        GameObject playBtn = CreateButton(canvasObj.transform, "PlayButton",
            "JUGAR", new Color(0.15f, 0.55f, 0.25f), 22,
            new Vector2(0.5f, 0.45f), new Vector2(0.5f, 0.45f), new Vector2(250, 60),
            new Vector2(0.5f, 0.5f));
        playBtn.GetComponent<Button>().onClick.AddListener(PlayGame);

        // Quit button
        GameObject quitBtn = CreateButton(canvasObj.transform, "QuitButton",
            "SALIR", new Color(0.55f, 0.15f, 0.15f), 22,
            new Vector2(0.5f, 0.35f), new Vector2(0.5f, 0.35f), new Vector2(250, 60),
            new Vector2(0.5f, 0.5f));
        quitBtn.GetComponent<Button>().onClick.AddListener(QuitGame);

        // Controls hint
        CreateText(canvasObj.transform, "Controls",
            "WASD: Mover | Shift: Sprint | Ctrl: Agacharse | Space: Saltar | 1: Espada | Click: Atacar",
            14, new Color(0.5f, 0.5f, 0.55f),
            new Vector2(0.5f, 0.08f), new Vector2(0.5f, 0.5f), new Vector2(900, 30));
    }

    private void PlayGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameSceneName);
    }

    private void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    /// <summary>
    /// Destroys leftover combat UI canvases from a previous play session.
    /// Uses <see cref="GameObject.Find(string)"/> per name to avoid expensive
    /// <c>FindObjectsOfType</c> iteration.
    /// </summary>
    private void DestroyCombatUI()
    {
        string[] combatNames = { "PlayerHUD", "EnemyHealthCanvas", "GameOverCanvas", "GameOverPanel" };
        foreach (string n in combatNames)
        {
            GameObject obj = GameObject.Find(n);
            if (obj != null)
                Destroy(obj);
        }
    }

    /// <summary>
    /// Removes any pre-existing <see cref="UnityEngine.EventSystems.EventSystem"/>
    /// from the scene so the menu can create a fresh one.
    /// </summary>
    private void DestroyOldEventSystem()
    {
        var es = FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>();
        if (es != null)
            Destroy(es.gameObject);
    }

    // ── UI Helpers ─────────────────────────────────────────────────────────

    private GameObject CreateImage(Transform parent, string name, Color color,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 sizeDelta, Vector2 pivot)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);

        RectTransform rect = obj.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.sizeDelta = sizeDelta;
        rect.pivot = pivot;

        Image img = obj.AddComponent<Image>();
        img.color = color;

        return obj;
    }

    private GameObject CreateText(Transform parent, string name, string text,
        int fontSize, Color color, Vector2 anchor, Vector2 pivot, Vector2 sizeDelta)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);

        RectTransform rect = obj.AddComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.sizeDelta = sizeDelta;
        rect.pivot = pivot;

        TextMeshProUGUI tmp = obj.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.color = color;
        tmp.alignment = TextAlignmentOptions.Center;

        return obj;
    }

    private GameObject CreateButton(Transform parent, string name, string label,
        Color bgColor, int fontSize, Vector2 anchor, Vector2 pivot, Vector2 sizeDelta, Vector2 btnPivot)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);

        RectTransform rect = obj.AddComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.sizeDelta = sizeDelta;
        rect.pivot = btnPivot;

        Image img = obj.AddComponent<Image>();
        img.color = bgColor;

        Button btn = obj.AddComponent<Button>();
        ColorBlock cb = btn.colors;
        cb.normalColor = bgColor;
        cb.highlightedColor = bgColor * 1.3f;
        cb.pressedColor = bgColor * 0.7f;
        btn.colors = cb;

        GameObject textObj = new GameObject("Label");
        textObj.transform.SetParent(obj.transform, false);

        RectTransform textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;

        TextMeshProUGUI tmp = textObj.AddComponent<TextMeshProUGUI>();
        tmp.text = label;
        tmp.fontSize = fontSize;
        tmp.color = Color.white;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.fontStyle = FontStyles.Bold;

        return obj;
    }
}
