using UnityEngine;

/// <summary>
/// Manages the character selection flow: saves selection and loads the game scene.
/// Can be used standalone or by CharacterSelectionUI.
/// </summary>
public class CharacterSelectionManager : MonoBehaviour
{
    [SerializeField]
    private CharacterDatabase characterDatabase;

    [SerializeField]
    private string gameSceneName = "SampleScene";

    private int currentVariantIndex = 0;
    private int currentSkinTone = 0;

    public int CurrentVariantIndex => currentVariantIndex;
    public int CurrentSkinTone => currentSkinTone;

    private void Start()
    {
        currentVariantIndex = CharacterPrefs.SelectedIndex;
        currentSkinTone = CharacterPrefs.SelectedSkinTone;
    }

    public void SelectVariant(int index)
    {
        if (characterDatabase != null && index >= 0 && index < characterDatabase.Count)
            currentVariantIndex = index;
    }

    public void SetSkinTone(int tone)
    {
        currentSkinTone = Mathf.Clamp(tone, 0, 1);
    }

    public void ToggleSkinTone()
    {
        currentSkinTone = 1 - currentSkinTone;
    }

    public void ConfirmAndPlay()
    {
        CharacterPrefs.SaveSelection(currentVariantIndex, currentSkinTone);
        UnityEngine.SceneManagement.SceneManager.LoadScene(gameSceneName);
    }

    public CharacterVariant GetCurrentVariant()
    {
        if (characterDatabase == null)
            return null;
        return characterDatabase.GetVariant(currentVariantIndex);
    }
}
