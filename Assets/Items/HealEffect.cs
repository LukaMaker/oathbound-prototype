using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealEffect : ItemEffects
{
    [SerializeField] private float flat, mult;
    public override void TriggerEffect(Unit unit, Holder holder)
    {
        float healAmount = (flat + unit.stats.health * mult) * count;
        unit.Heal(healAmount);
    }
}
