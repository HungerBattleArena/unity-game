using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Slider slider;

    [SerializeField] private TMPro.TMP_Text healthText;
    [SerializeField] private float animationDuration = 0.2f;
    [SerializeField] private Color flashColor = Color.red;
    private Color originalColor;

    private void Awake()
    {
        if (healthText != null)
            originalColor = healthText.color;
    }

    public void UpdateHealthBar(float currentHealth, float maxHealth)
    {
        slider.value = currentHealth / maxHealth;

        if (healthText != null)
        {
            healthText.text = $"{currentHealth}/{maxHealth}";
            StopAllCoroutines();
            StartCoroutine(FlashTextEffect());
        }
    }

    private System.Collections.IEnumerator FlashTextEffect()
    {
        float t = 0f;
        while (t < animationDuration)
        {
            healthText.color = Color.Lerp(flashColor, originalColor, t / animationDuration);
            t += Time.deltaTime;
            yield return null;
        }
        healthText.color = originalColor;
    }
    
    // Update is called once per frame
    void Update()
    {
        
    }
}