using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthBar : MonoBehaviour
{
    [SerializeField] private Slider slider;

    public void UpdatePlayerHealthBar(float currentHealth, float maxHealth)
    {
        if (slider == null)
        {
            Debug.LogError("PlayerHealthBar: Slider is not assigned!");
            return;
        }

        float normalizedHealth = currentHealth / maxHealth;
        Debug.Log($"Updating health bar: {currentHealth}/{maxHealth} = {normalizedHealth}. Slider min: {slider.minValue}, max: {slider.maxValue}");
        slider.value = normalizedHealth;
    }
}