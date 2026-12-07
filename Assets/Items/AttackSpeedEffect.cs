using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackSpeedEffect : ItemEffects
{
    [SerializeField] private float flat, baseMult, mult;
    public override void TriggerEffect(Unit unit, Holder holder)
    {
        unit.stats.attackSpeed = 1 / unit.stats.attackSpeed;
        unit.stats.attackSpeed += (flat + (1 / unit.stats.baseAttackSpeed) * baseMult) * count;
        unit.stats.attackSpeed *= (mult - 1) * count + 1;
        unit.stats.attackSpeed = 1 / unit.stats.attackSpeed;
    }
}
