using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item : MonoBehaviour
{
    public string internalName;
    public string description;
    public int rarity;
    public Sprite itemSprite;
    [SerializeField] private int count = 1;
    public List<ItemEffects> passiveEffects;
    public List<ItemEffects> startEffects;
    public List<ItemEffects> onHitEffects;
    public List<ItemEffects> tickEffects;

    public void AddCount(int count)
    {
        this.count += count;
        foreach (ItemEffects effect in this.passiveEffects)
        {
            effect.count = this.count;
        }
        foreach (ItemEffects effect in this.startEffects)
        {
            effect.count = this.count;
        }
        foreach (ItemEffects effect in this.onHitEffects)
        {
            effect.count = this.count;
        }
        foreach (ItemEffects effect in this.tickEffects)
        {
            effect.count = this.count;
        }
    }
    public int GetCount()
    {
        return count;
    }
}
