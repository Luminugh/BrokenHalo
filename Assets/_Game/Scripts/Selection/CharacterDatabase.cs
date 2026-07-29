using UnityEngine;

/// <summary>
/// Stores a single character variant configuration: model prefab, materials, and display info.
/// </summary>
[System.Serializable]
public class CharacterVariant
{
    public string characterName;
    public GameObject modelPrefab;
    public Material bodyMaterialDark;
    public Material bodyMaterialLight;
    public Material hairMaterial;
    public Sprite preview;
}

/// <summary>
/// ScriptableObject that holds all available character variants for selection.
/// Create via Assets > Create > BrokenHalo > Character Database.
/// </summary>
[CreateAssetMenu(fileName = "CharacterDatabase", menuName = "BrokenHalo/Character Database")]
public class CharacterDatabase : ScriptableObject
{
    [SerializeField]
    private CharacterVariant[] variants = new CharacterVariant[0];

    public CharacterVariant[] Variants => variants;

    public int Count => variants != null ? variants.Length : 0;

    public CharacterVariant GetVariant(int index)
    {
        if (variants == null || index < 0 || index >= variants.Length)
            return null;
        return variants[index];
    }
}
