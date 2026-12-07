using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthEffect : ItemEffects
{
    [SerializeField] private bool heal;
    [SerializeField] private float flat, baseMult, mult;
    public override void TriggerEffect(Unit unit, Holder holder)
    {
        float newHealth = unit.stats.health;
        newHealth += (flat + unit.stats.baseHealth * baseMult) * count;
        newHealth *= (mult - 1) * count + 1;
        float add = newHealth - unit.stats.health;
        unit.stats.health += add;
        
        if (heal)
        {
            unit.stats.curHealth += add/count;
        }
    }
}
