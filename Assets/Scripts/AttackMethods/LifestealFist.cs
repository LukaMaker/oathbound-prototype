using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LifestealFist : AttackMethod
{
    public int hitCount = 1;
    public float lifestealPercent;
    public override IEnumerator Attack(Unit self, List<Unit> targets, float speed) //waits half attSpeed then attacks
    {
        transform.eulerAngles += Vector3.up * 180;
        yield return new WaitForSeconds(speed / 2);

        int count = hitCount;
        foreach (Unit target in targets)
        {
            if (target) //from list of targets attacks the first one
            {
                if (isSpecial)
                {
                    self.Heal(target.Damage(self.stats.attackDamage * (1+0.1f*self.stats.spScale)) * lifestealPercent * (1 + 0.1f * self.stats.spScale));
                } else
                {
                    self.Heal(target.Damage(self.stats.attackDamage) * lifestealPercent);
                }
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
