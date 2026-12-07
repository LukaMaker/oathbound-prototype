using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ItemView : MonoBehaviour
{
    private ItemHolder selectedItemHolder;
    [SerializeField] private GameObject itemDesc;
    [SerializeField] private TextMeshProUGUI itemTitle, itemDescription;
    void Start()
    {
        itemDesc.SetActive(false);
    }

    public void AddItemHolder(ItemHolder itemHolder)
    {
        if (itemHolder)
        {
            selectedItemHolder = itemHolder;
            itemDesc.SetActive(true);
            itemTitle.text = itemHolder.heldItem.GetComponent<Item>().internalName;
            itemDescription.text = itemHolder.heldItem.GetComponent<Item>().description;
        } else
        {
            itemDesc.SetActive(false);
        }
    }
}
