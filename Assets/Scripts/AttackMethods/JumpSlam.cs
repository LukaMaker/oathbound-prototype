using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JumpSlam : AttackMethod
{
    public override IEnumerator Attack(Unit self, List<Unit> targets, float speed) //waits half attSpeed then attacks
    {
        self.AddShield(10 * (1 + 0.1f * self.stats.spScale));
        yield return new WaitForSeconds(speed * 0.55f);
        print(targets.Count);
        foreach (Unit target in targets)
        {
            target.Damage(self.stats.attackDamage * (1 + 0.1f * self.stats.spScale));
        }
        yield return new WaitForSeconds(speed * 0.45f);
    }
}
