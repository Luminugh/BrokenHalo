using UnityEngine;

/// <summary>
/// Static class to persist character selection across scenes using PlayerPrefs.
/// </summary>
public static class CharacterPrefs
{
    private const string SelectedIndexKey = "SelectedCharacterIndex";
    private const string SelectedSkinKey = "SelectedSkinTone";

    /// <summary>
    /// Gets or sets the selected character variant index.
    /// </summary>
    public static int SelectedIndex
    {
        get => PlayerPrefs.GetInt(SelectedIndexKey, 0);
        set => PlayerPrefs.SetInt(SelectedIndexKey, value);
    }

    /// <summary>
    /// Gets or sets the selected skin tone index (0 = dark, 1 = light).
    /// </summary>
    public static int SelectedSkinTone
    {
        get => PlayerPrefs.GetInt(SelectedSkinKey, 0);
        set => PlayerPrefs.SetInt(SelectedSkinKey, value);
    }

    /// <summary>
    /// Saves the combined selection (character + skin tone) as a single variant index.
    /// The variant index encodes both: variantIndex * 2 + skinToneIndex.
    /// </summary>
    public static void SaveSelection(int variantIndex, int skinToneIndex)
    {
        SelectedIndex = variantIndex;
        SelectedSkinTone = skinToneIndex;
        PlayerPrefs.Save();
    }

    /// <summary>
    /// Gets the flat index into a combined array of all variants x skin tones.
    /// </summary>
    /// <param name="variantCount">Total number of character variants available.</param>
    /// <returns>Clamped flat index valid for a array of size <c>variantCount * 2</c>.</returns>
    public static int GetFlatIndex(int variantCount)
    {
        int index = SelectedIndex * 2 + SelectedSkinTone;
        int maxIndex = variantCount * 2 - 1;
        return Mathf.Clamp(index, 0, Mathf.Max(0, maxIndex));
    }

    /// <summary>
    /// Validates and clamps the stored selection values so they are within legal range.
    /// Call this on scene load before using <see cref="SelectedIndex"/> or <see cref="SelectedSkinTone"/>.
    /// </summary>
    /// <param name="variantCount">Total number of character variants available.</param>
    public static void Validate(int variantCount)
    {
        SelectedIndex = Mathf.Clamp(SelectedIndex, 0, Mathf.Max(0, variantCount - 1));
        SelectedSkinTone = Mathf.Clamp(SelectedSkinTone, 0, 1);
        PlayerPrefs.Save();
    }

    /// <summary>
    /// Clears all saved character selections.
    /// </summary>
    public static void Clear()
    {
        PlayerPrefs.DeleteKey(SelectedIndexKey);
        PlayerPrefs.DeleteKey(SelectedSkinKey);
        PlayerPrefs.Save();
    }
}
