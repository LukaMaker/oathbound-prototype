using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemController : MonoBehaviour
{
    [SerializeField] private List<GameObject> items = new List<GameObject>();
    private List<string> itemNames = new List<string>();
    private Unit unit;
    private void Awake()
    {
        unit = GetComponent<Unit>();
    }
    
    public void AddItem(GameObject item)
    {
        if (itemNames.Contains(item.GetComponent<Item>().internalName))
        {
            print("adding count");
            GetObject(items, item).GetComponent<Item>().AddCount(1);
        } else
        {
            itemNames.Add(item.GetComponent<Item>().internalName);
            items.Add(Instantiate(item, transform));
        }
    }
    public List<GameObject> GetItems()
    {
        print(items.Count);
        return items;
    }
    private GameObject GetObject(List<GameObject> objects, GameObject obj) //obj needs to exist to call
    {
        foreach (GameObject o in objects)
        {
            if (o.GetComponent<Item>().internalName.Equals(obj.GetComponent<Item>().internalName))
            {
                return o;
            }
        }
        return null;
    }
    public void PassiveEffects()
    {
        foreach (GameObject itemObj in items) { 
            Item item = itemObj.GetComponent<Item>();
            foreach (ItemEffects effect in item.passiveEffects)
            {
                if (unit != null)
                {
                    if (unit.holder != null)
                    {
                        effect.TriggerEffect(unit, GetComponentInParent<Holder>());
                    }
                }
            }
        }
    }
    public void TickEffects()
    {
        foreach (GameObject itemObj in items)
        {
            Item item = itemObj.GetComponent<Item>();
            foreach (ItemEffects effect in item.tickEffects)
            {
                if (unit != null)
                {
                    if (unit.holder != null)
                    {
                        effect.TriggerEffect(unit, GetComponentInParent<Holder>());
                    }
                }
            }
        }
    }
}
