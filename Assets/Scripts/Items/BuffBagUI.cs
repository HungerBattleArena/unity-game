using System.Collections.Generic;
using UnityEngine;

public class BuffBagUI : MonoBehaviour
{
    [Header("References")]
    public BuffBag buffBag;
    public GameObject buffItemPrefab;
    public Transform buffContainer;

    [Header("Settings")]
    public bool updateOnStart = true;

    private List<GameObject> spawnedBuffItems = new List<GameObject>();

    void Start()
    {
        if (updateOnStart)
        {
            DisplayBuffs();
        }
    }

    public void DisplayBuffs()
    {
        // Clear existing buff items
        ClearBuffs();

        if (buffBag == null)
        {
            Debug.LogWarning("BuffBag reference is not assigned!");
            return;
        }

        if (buffItemPrefab == null)
        {
            Debug.LogWarning("BuffItemPrefab is not assigned!");
            return;
        }

        if (buffContainer == null)
        {
            Debug.LogWarning("BuffContainer is not assigned!");
            return;
        }

        // Spawn a UI element for each buff
        foreach (Buff buff in buffBag.buffList)
        {
            if (buff != null)
            {
                GameObject buffItemObj = Instantiate(buffItemPrefab, buffContainer);
                BuffItemUI buffItemUI = buffItemObj.GetComponent<BuffItemUI>();

                if (buffItemUI != null)
                {
                    buffItemUI.SetupBuffItem(buff);
                }

                spawnedBuffItems.Add(buffItemObj);
            }
        }
    }

    public void ClearBuffs()
    {
        foreach (GameObject buffItem in spawnedBuffItems)
        {
            if (buffItem != null)
            {
                Destroy(buffItem);
            }
        }
        spawnedBuffItems.Clear();
    }

    public void RefreshBuffs()
    {
        DisplayBuffs();
    }
}
