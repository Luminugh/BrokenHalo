using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Shows the currently equipped weapon on the HUD with color feedback.
/// </summary>
public class WeaponIndicatorUI : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI weaponText;

    [SerializeField]
    private Image weaponBackground;

    private PlayerCombat playerCombat;
    private Color equippedColor = new Color(0.15f, 0.5f, 0.2f, 0.9f);
    private Color unequippedColor = new Color(0.15f, 0.15f, 0.15f, 0.85f);

    private void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            playerCombat = player.GetComponent<PlayerCombat>();
    }

    private void Update()
    {
        if (playerCombat == null)
            return;

        UpdateDisplay(playerCombat.IsSwordEquipped);
    }

    private void UpdateDisplay(bool swordEquipped)
    {
        if (weaponText != null)
        {
            weaponText.text = swordEquipped ? "[1] ESPADA" : "[1] VACIO";
            weaponText.color = swordEquipped ? new Color(0.8f, 1f, 0.8f) : new Color(0.6f, 0.6f, 0.6f);
        }

        if (weaponBackground != null)
            weaponBackground.color = swordEquipped ? equippedColor : unequippedColor;
    }
}
