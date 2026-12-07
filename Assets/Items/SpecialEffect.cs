using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpecialEffect : ItemEffects
{
    [SerializeField] private float flat, baseMult, mult;
    public override void TriggerEffect(Unit unit, Holder holder)
    {
        unit.stats.spScale += (flat + unit.stats.baseSpScale * baseMult) * count;
        unit.stats.spScale *= (mult - 1) * count + 1;
    }
}
