using UnityEngine;
using UnityEngine.InputSystem;

public class BuffBagTest : MonoBehaviour
{
    [Header("References")]
    public BuffBag buffBag;
    public BuffBagUI buffBagUI;

    [Header("Buff References (Assign in Inspector)")]
    public Buff buff1;
    public Buff buff2;
    public Buff buff3;
    public Buff buff4;

    void Update()
    {
        // Press 1-4 to add specific buffs
        if (Keyboard.current.kKey.isPressed && buff1 != null)
        {
            AddBuff(buff1);
        }
        else if (Keyboard.current.lKey.isPressed && buff2 != null)
        {
            AddBuff(buff2);
        }
        else if (Keyboard.current.mKey.isPressed && buff3 != null)
        {
            AddBuff(buff3);
        }
        else if (Keyboard.current.nKey.isPressed && buff4 != null)
        {
            AddBuff(buff4);
        }
        
        // Press R to remove all buffs (reset)
        if (Keyboard.current.rKey.isPressed)
        {
            RemoveAllBuffs();
        }
    }

    void AddBuff(Buff buff)
    {
        if (buffBag != null)
        {
            // Check if buff already exists, increase amount instead
            Buff existingBuff = buffBag.buffList.Find(b => b != null && b.buffName == buff.buffName);
            
            if (existingBuff != null)
            {
                existingBuff.buffAmount++;
            }
            else
            {
                buffBag.buffList.Add(buff);
            }

            // Refresh UI
            if (buffBagUI != null)
            {
                buffBagUI.RefreshBuffs();
            }

            Debug.Log($"Added {buff.buffName} (Amount: {buff.buffAmount})");
        }
    }

    void RemoveAllBuffs()
    {
        if (buffBag != null)
        {
            buffBag.buffList.Clear();
            
            if (buffBagUI != null)
            {
                buffBagUI.RefreshBuffs();
            }

            Debug.Log("All buffs removed!");
        }
    }
}