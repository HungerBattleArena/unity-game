using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BuffItemUI : MonoBehaviour
{
    public Image buffIcon;
    public TextMeshProUGUI buffAmountText;

    public void SetupBuffItem(Buff buff)
    {
        if (buff == null)
        {
            gameObject.SetActive(false);
            return;
        }

        gameObject.SetActive(true);

        if (buffIcon != null && buff.buffSprite != null)
        {
            buffIcon.sprite = buff.buffSprite;
        }

        if (buffAmountText != null)
        {
            buffAmountText.text = buff.buffAmount.ToString();
        }
    }
}
