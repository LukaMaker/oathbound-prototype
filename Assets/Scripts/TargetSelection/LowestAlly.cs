using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LowestAlly : TargetMethod //lowest % health
{
    public override List<Unit> GetTargets(List<((int, int), GameObject, float)> enemiesInRange, List<((int, int), GameObject, float)> alliesInRange)
    {
        List<Unit> output = new List<Unit>();
        int allies = alliesInRange.Count;
        for (int i = 0; i < allies; i++)
        {
            if (alliesInRange.Count > 0)
            {
                float lowestHealth = alliesInRange[0].Item2.GetComponent<Unit>().GetHpRatio();
                ((int, int), GameObject, float) lowest = alliesInRange[0];
                foreach (((int, int), GameObject, float) ally in alliesInRange)
                {
                    if (ally.Item2.GetComponent<Unit>().GetHpRatio() < lowestHealth)
                    {
                        lowestHealth = ally.Item2.GetComponent<Unit>().GetHpRatio();
                        lowest = ally;
                    }
                }
                output.Add(lowest.Item2.GetComponent<Unit>());
                alliesInRange.Remove(lowest);
            }
        }
        return output;
    }
}
