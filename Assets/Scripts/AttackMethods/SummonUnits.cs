using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SummonUnits : AttackMethod
{
    public GameObject summonUnit;
    public int summonAmount;
    private GameController controller;
    private void Start()
    {
        controller = FindObjectOfType<GameController>();
    }
    public override IEnumerator Attack(Unit self, List<Unit> targets, float speed) //wait 75% then cast
    {
        yield return new WaitForSeconds(speed * 0.5f);

        int count = summonAmount;
        for (int i = -1; i < 2; i ++)
        {
            for (int j = -1; j < 2; j++)
            {
                if (count > 0)
                {
                    GameObject curSummon = Instantiate(summonUnit);
                    if (controller.SummonEnemy(self.holder.x + j, self.holder.z + i, curSummon))
                    {
                        if (isSpecial)
                        {
                            curSummon.GetComponent<Unit>().stats.health *= (1 + 0.1f * self.stats.spScale);
                            curSummon.GetComponent<Unit>().stats.curHealth *= (1 + 0.1f * self.stats.spScale);
                            curSummon.GetComponent<Unit>().stats.attackDamage *= (1 + 0.1f * self.stats.spScale);
                            curSummon.GetComponent<Unit>().stats.attackSpeed *= (1 + 0.1f * self.stats.spScale);
                            curSummon.GetComponent<Unit>().stats.moveSpeed *= (1 + 0.1f * self.stats.spScale);
                        }
                        count--;
                    } else
                    {
                        Destroy(curSummon);
                    }
                }
            }
        }

        yield return new WaitForSeconds(speed * 0.5f);
    }
}
