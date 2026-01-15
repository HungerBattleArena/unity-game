using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthBar : MonoBehaviour
{
    [SerializeField] private Slider slider;

    public void UpdatePlayerHealthBar(float currentHealth, float maxHealth)
    {
        if (slider == null)
        {
            return;
        }

        float normalizedHealth = currentHealth / maxHealth;
        slider.value = normalizedHealth;
    }
}