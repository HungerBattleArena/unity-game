using System.Collections.Generic;
using UnityEngine;

public class BuffBag : MonoBehaviour
{
    public GameObject buffItemPrefab;
    public List<Buff> buffList = new List<Buff>();

    // Get a random buffed item from available buffs
    public Buff GetBuffedItem()
    {
        List<Buff> availableBuffs = new List<Buff>(buffList);
        
        // Remove null entries
        availableBuffs.RemoveAll(buff => buff == null);
        
        // Return null if no buffs available
        if (availableBuffs.Count == 0)
        {
            Debug.LogWarning("No buffs available in the buff list!");
            return null;
        }
        
        // Return a random buff
        int randomIndex = Random.Range(0, availableBuffs.Count);
        return availableBuffs[randomIndex];
    }

    // Display all buffed items in the console
    public void DisplayBuffList()
    {
        if (buffList.Count == 0)
        {
            return;
        }
    }

    // Get count of valid (non-null) buffs
    public int GetValidBuffCount()
    {
        int count = 0;
        foreach (Buff buff in buffList)
        {
            if (buff != null)
                count++;
        }
        return count;
    }

    // Example: Call this in Start() to display buffs on game start
    void Start()
    {
        DisplayBuffList();
    }
}
