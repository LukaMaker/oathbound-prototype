using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KnightShield : AttackMethod
{
    public float shieldAmount, armourAmount;
    public override IEnumerator Attack(Unit self, List<Unit> target, float speed)
    {
        if (isSpecial)
        {
            self.AddShield(shieldAmount + 0.1f * self.stats.spScale * shieldAmount);
            self.AddArmour(armourAmount + 0.1f * self.stats.spScale * armourAmount);
        }
        else
        {
            self.AddShield(shieldAmount);
            self.AddArmour(armourAmount);
        }
        yield return new WaitForSeconds(speed);
    }
}
