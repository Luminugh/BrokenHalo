using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// UI controller for the character selection screen.
/// Displays available characters and skin tones, handles selection and scene loading.
/// </summary>
public class CharacterSelectionUI : MonoBehaviour
{
    [Header("Database")]
    [SerializeField]
    private CharacterDatabase characterDatabase;

    [Header("UI References")]
    [SerializeField]
    private Transform previewContainer;

    [SerializeField]
    private Button confirmButton;

    [SerializeField]
    private Button nextSkinButton;

    [SerializeField]
    private Button prevSkinButton;

    [SerializeField]
    private TextMeshProUGUI characterNameText;

    [SerializeField]
    private TextMeshProUGUI skinToneText;

    [SerializeField]
    private TextMeshProUGUI instructionText;

    [SerializeField]
    private Image previewImage;

    [Header("Settings")]
    [SerializeField]
    private string gameSceneName = "SampleScene";

    private int selectedIndex = 0;
    private int selectedSkinTone = 0;
    private string[] skinToneNames = { "Oscuro", "Claro" };

    private void Start()
    {
        selectedIndex = CharacterPrefs.SelectedIndex;
        selectedSkinTone = CharacterPrefs.SelectedSkinTone;

        if (confirmButton != null)
            confirmButton.onClick.AddListener(OnConfirm);

        if (nextSkinButton != null)
            nextSkinButton.onClick.AddListener(OnNextSkin);

        if (prevSkinButton != null)
            prevSkinButton.onClick.AddListener(OnPrevSkin);

        if (instructionText != null)
            instructionText.text = "Usa los botones para elegir personaje y tono de piel. Presiona JUGAR para comenzar.";

        UpdateDisplay();
    }

    private void Update()
    {
        if (characterDatabase == null || characterDatabase.Count == 0)
            return;

        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
        {
            selectedIndex = (selectedIndex + 1) % characterDatabase.Count;
            UpdateDisplay();
        }
        else if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
        {
            selectedIndex = (selectedIndex - 1 + characterDatabase.Count) % characterDatabase.Count;
            UpdateDisplay();
        }
        else if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
        {
            OnConfirm();
        }
    }

    private void UpdateDisplay()
    {
        if (characterDatabase == null || characterDatabase.Count == 0)
        {
            if (characterNameText != null)
                characterNameText.text = "Sin personajes disponibles";
            return;
        }

        if (selectedIndex < 0 || selectedIndex >= characterDatabase.Count)
            selectedIndex = 0;

        CharacterVariant variant = characterDatabase.GetVariant(selectedIndex);
        if (variant == null)
            return;

        if (characterNameText != null)
            characterNameText.text = variant.characterName;

        if (skinToneText != null)
            skinToneText.text = skinToneNames[selectedSkinTone];

        if (previewImage != null)
        {
            if (variant.preview != null)
            {
                previewImage.sprite = variant.preview;
                previewImage.color = Color.white;
            }
            else
            {
                previewImage.sprite = null;
                Material mat = selectedSkinTone == 0 ? variant.bodyMaterialDark : variant.bodyMaterialLight;
                Color matColor = mat != null ? mat.color : new Color(0.4f, 0.5f, 0.7f);
                previewImage.color = matColor * 1.5f;
            }
        }
    }

    private void OnNextSkin()
    {
        selectedSkinTone = (selectedSkinTone + 1) % 2;
        UpdateDisplay();
    }

    private void OnPrevSkin()
    {
        selectedSkinTone = (selectedSkinTone - 1 + 2) % 2;
        UpdateDisplay();
    }

    private void OnConfirm()
    {
        CharacterPrefs.SaveSelection(selectedIndex, selectedSkinTone);
        UnityEngine.SceneManagement.SceneManager.LoadScene(gameSceneName);
    }
}
