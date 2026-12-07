using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackpackController : MonoBehaviour
{
    public GameObject bred, armourPlate, lightningBuff, canteen, magicOrb;
    [SerializeField] private ItemHolder[] itemHolders = new ItemHolder[20];
    [SerializeField] private GameObject itemHolder;
    [SerializeField] private Transform backpackItems;

    void Start()
    {
        int width = 4, height = 5;
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                itemHolders[i + j * width] = Instantiate(itemHolder, backpackItems).GetComponent<ItemHolder>();
                itemHolders[i + j * width].transform.localPosition = new Vector3(50 + i * 96, -50 -j * 96, 0);
            }
        }
        DropInItem(bred);
        DropInItem(bred);
        DropInItem(armourPlate);
        DropInItem(bred);
        DropInItem(lightningBuff);
        DropInItem(lightningBuff);
        DropInItem(lightningBuff);
        DropInItem(lightningBuff);
        DropInItem(lightningBuff);
        DropInItem(canteen);
        DropInItem(magicOrb);
        DropInItem(magicOrb);
        DropInItem(magicOrb);
        DropInItem(magicOrb);
        DropInItem(magicOrb);
        EnableBackpack();
    }
    public List<Color> GetRarityColours()
    {
        return itemHolders[0].rarityColours;
    }
    public void ClearBackpack()
    {
        foreach (ItemHolder itemHolder in itemHolders)
        {
            itemHolder.SetItem(null, 0);
        }
    }
    public bool DropInItem(GameObject item) //true if placed, false if empty
    {
        foreach (ItemHolder itemHolder in itemHolders) //search for copy first
        {
            if (itemHolder.heldItem == item)
            {
                itemHolder.AddItem(item);
                return true;
            }
        }
        foreach (ItemHolder itemHolder in itemHolders) //otherwise place in first null
        {
            if (itemHolder.heldItem == null)
            {
                itemHolder.AddItem(item);
                return true;
            }
        }

        return false;
    }
    public void EnableBackpack()
    {
        backpackItems.gameObject.SetActive(true);
    }
    public void DisableBackpack()
    {
        backpackItems.gameObject.SetActive(false);
    }
}
