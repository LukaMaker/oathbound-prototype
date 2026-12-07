using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArmourEffect : ItemEffects
{
    [SerializeField] private float flat, baseMult, mult;
    public override void TriggerEffect(Unit unit, Holder holder)
    {
        unit.stats.armour += (flat + unit.stats.baseArmour * baseMult) * count;
        unit.stats.armour *= (mult - 1) * count + 1;
    }
}
