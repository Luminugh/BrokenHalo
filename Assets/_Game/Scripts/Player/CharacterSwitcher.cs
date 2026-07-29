using UnityEngine;

/// <summary>
/// Manages character model swapping at runtime.
/// Attach to the Player GameObject. Requires a character model to be a child.
/// </summary>
public class CharacterSwitcher : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private CharacterDatabase characterDatabase;

    [SerializeField]
    private Transform modelContainer;

    [SerializeField]
    private RuntimeAnimatorController playerAnimatorController;

    [Header("Settings")]
    [SerializeField]
    private KeyCode switchKey = KeyCode.Alpha2;

    private int currentIndex = 0;
    private int currentSkinTone = 0;
    private GameObject currentModel;
    private Animator animator;

    public int CurrentIndex => currentIndex;
    public int CurrentSkinTone => currentSkinTone;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        if (modelContainer == null)
            modelContainer = transform;
    }

    private void Start()
    {
        int savedIndex = CharacterPrefs.SelectedIndex;
        int savedSkin = CharacterPrefs.SelectedSkinTone;
        ApplySelection(savedIndex, savedSkin);
    }

    private void Update()
    {
        if (Input.GetKeyDown(switchKey))
        {
            CycleCharacter();
        }
    }

    public void CycleCharacter()
    {
        if (characterDatabase == null || characterDatabase.Count == 0)
            return;

        int totalVariants = characterDatabase.Count * 2;
        int currentFlat = currentIndex * 2 + currentSkinTone;
        int nextFlat = (currentFlat + 1) % totalVariants;

        int nextIndex = nextFlat / 2;
        int nextSkin = nextFlat % 2;

        ApplySelection(nextIndex, nextSkin);
        CharacterPrefs.SaveSelection(nextIndex, nextSkin);
    }

    public void ApplySelection(int variantIndex, int skinToneIndex)
    {
        if (characterDatabase == null)
            return;

        CharacterVariant variant = characterDatabase.GetVariant(variantIndex);
        if (variant == null || variant.modelPrefab == null)
            return;

        currentIndex = variantIndex;
        currentSkinTone = skinToneIndex;

        if (currentModel != null)
            Destroy(currentModel);

        currentModel = Instantiate(variant.modelPrefab, modelContainer);
        currentModel.transform.localPosition = Vector3.zero;
        currentModel.transform.localRotation = Quaternion.identity;

        SkinnedMeshRenderer renderer = currentModel.GetComponentInChildren<SkinnedMeshRenderer>();
        if (renderer != null)
        {
            Material mat = skinToneIndex == 0 ? variant.bodyMaterialDark : variant.bodyMaterialLight;
            if (mat != null)
                renderer.sharedMaterial = mat;
        }

        if (animator == null)
            animator = GetComponent<Animator>();

        if (animator != null)
        {
            if (playerAnimatorController != null)
                animator.runtimeAnimatorController = playerAnimatorController;

            Animator modelAnimator = currentModel.GetComponentInChildren<Animator>();
            if (modelAnimator != null && modelAnimator.avatar != null)
            {
                animator.avatar = modelAnimator.avatar;
                Destroy(modelAnimator);
            }
        }
    }

    public void SetModelContainer(Transform container)
    {
        modelContainer = container;
    }
}
