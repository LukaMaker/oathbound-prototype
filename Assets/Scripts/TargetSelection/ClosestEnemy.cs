using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClosestEnemy : TargetMethod
{
    public override List<Unit> GetTargets(List<((int, int), GameObject, float)> enemiesInRange, List<((int, int), GameObject, float)> alliesInRange)
    {
        List<Unit> output = new List<Unit>();
        int enemies = enemiesInRange.Count;
        for (int i = 0; i < enemies; i++)
        {
            if (enemiesInRange.Count > 0)
            {
                float closestRange = enemiesInRange[0].Item3;
                ((int, int), GameObject, float) closest = enemiesInRange[0];
                foreach (((int, int), GameObject, float) enemy in enemiesInRange)
                {
                    if (enemy.Item3 < closestRange)
                    {
                        closestRange = enemy.Item3;
                        closest = enemy;
                    }
                }
                output.Add(closest.Item2.GetComponent<Unit>());
                enemiesInRange.Remove(closest);
            }
        }
        return output;
    }
}
