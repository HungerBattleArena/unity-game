using UnityEngine;
using UnityEngine.UI;

public class PlayerShieldBar : MonoBehaviour
{
    [SerializeField] private Slider slider;

    public void UpdatePlayerShieldBar(float currentShield, float maxShield)
    {
        if (slider == null)
        {
            return;
        }

        float normalizedShield = maxShield > 0 ? currentShield / maxShield : 0;
        Debug.Log("Normalized Shield: " + normalizedShield);
        slider.value = normalizedShield;
        Debug.Log("Slider Value: " + slider.value);
    }
}
