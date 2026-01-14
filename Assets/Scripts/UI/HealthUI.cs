using UnityEngine;
using TMPro;
using System.Collections;

public class HealthUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI healthText;
    private PlayerStats playerStats;
    private Coroutine flashCoroutine;
    private float lastHealth;

    private void Start()
    {
        playerStats = FindObjectOfType<PlayerStats>();
        if (playerStats != null)
        {
            lastHealth = playerStats.Health;
            playerStats.onHealthChangedCallback += UpdateHealthText;
            UpdateHealthText();
        }
        else
        {
            Debug.LogError("HealthUI: PlayerStats not found in scene.");
        }
    }

    private void OnDestroy()
    {
        if (playerStats != null)
            playerStats.onHealthChangedCallback -= UpdateHealthText;
    }

    private void UpdateHealthText()
    {
        if (healthText == null || playerStats == null)
            return;

        if (playerStats.Health < lastHealth)
        {
            if (flashCoroutine != null)
                StopCoroutine(flashCoroutine);
            flashCoroutine = StartCoroutine(FlashRed());
        }

        lastHealth = playerStats.Health;
        healthText.text = $"HP: {playerStats.Health:F0} / {playerStats.MaxHealth:F0}";
    }

    private IEnumerator FlashRed()
    {
        Color originalColor = healthText.color;
        healthText.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        healthText.color = originalColor;
    }
}
