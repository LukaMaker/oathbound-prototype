using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealAlly : AttackMethod
{
    public int healCount;
    public float baseHeal = 5, healScale = 0.5f;
    public override IEnumerator Attack(Unit self, List<Unit> targets, float speed) //wait 75% then cast
    {
        yield return new WaitForSeconds(speed * 0.5f);

        int count = healCount;
        foreach (Unit target in targets)
        {
            if (target)
            {
                if (isSpecial)
                {
                    target.Heal(baseHeal + healScale * self.stats.spScale);
                } else
                {
                    target.Heal(baseHeal);
                }
                count--;
                if (count == 0)
                {
                    break;
                }
            }
        }

        yield return new WaitForSeconds(speed * 0.5f);
    }
}
