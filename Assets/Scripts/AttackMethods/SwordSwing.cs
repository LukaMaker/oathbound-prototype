using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwordSwing : AttackMethod
{
    public int hitCount = 1;
    public override IEnumerator Attack(Unit self, List<Unit> targets, float speed) //waits half attSpeed then attacks
    {
        yield return new WaitForSeconds(speed / 2);

        int count = hitCount;
        foreach (Unit target in targets)
        {
            if (target) //from list of targets attacks the first one
            {
                target.Damage(self.stats.attackDamage);
                count--;
                if (count == 0)
                {
                    break;
                }
            }
        }
        yield return new WaitForSeconds(speed / 2);
    }
}
