using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// Displays the Game Over panel with restart and main menu options.
/// </summary>
public class GameOverUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    [Tooltip("Root panel of the Game Over screen.")]
    private GameObject panel;

    [SerializeField]
    [Tooltip("Restart button.")]
    private Button restartButton;

    [SerializeField]
    [Tooltip("Main menu button.")]
    private Button menuButton;

    [SerializeField]
    [Tooltip("Title text.")]
    private TextMeshProUGUI messageText;

    [SerializeField]
    [Tooltip("Full-screen dark overlay behind the panel.")]
    private Image overlayImage;

    [Header("Settings")]
    [SerializeField]
    [Tooltip("Delay before buttons become clickable.")]
    private float enableDelay = 1f;

    [SerializeField]
    [Tooltip("Name of the main menu scene.")]
    private string menuSceneName = "MainMenu";

    private void Awake()
    {
        if (panel != null)
            panel.SetActive(false);

        if (overlayImage != null)
        {
            Color c = overlayImage.color;
            c.a = 0f;
            overlayImage.color = c;
        }
    }

    private void Start()
    {
        if (restartButton != null)
            restartButton.onClick.AddListener(RestartGame);

        if (menuButton != null)
            menuButton.onClick.AddListener(GoToMenu);
    }

    private void OnDestroy()
    {
        if (restartButton != null)
            restartButton.onClick.RemoveListener(RestartGame);

        if (menuButton != null)
            menuButton.onClick.RemoveListener(GoToMenu);
    }

    /// <summary>
    /// Shows the Game Over panel.
    /// </summary>
    public void ShowGameOver()
    {
        GameEvents.OnGameOverShown();

        if (panel != null)
            panel.SetActive(true);

        if (overlayImage != null)
        {
            Color c = overlayImage.color;
            c.a = 0.75f;
            overlayImage.color = c;
        }

        if (messageText != null)
            messageText.text = "GAME OVER";

        if (restartButton != null)
        {
            restartButton.interactable = false;
            Invoke(nameof(EnableButtons), enableDelay);
        }

        if (menuButton != null)
            menuButton.interactable = false;
    }

    private void EnableButtons()
    {
        if (restartButton != null)
            restartButton.interactable = true;

        if (menuButton != null)
            menuButton.interactable = true;
    }

    private void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void GoToMenu()
    {
        Time.timeScale = 1f;
        if (!string.IsNullOrEmpty(menuSceneName))
        {
            SceneManager.LoadScene(menuSceneName);
        }
        else
        {
            SceneManager.LoadScene(0);
        }
    }
}
