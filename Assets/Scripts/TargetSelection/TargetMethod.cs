using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class TargetMethod : MonoBehaviour
{
    public abstract List<Unit> GetTargets(List<((int, int), GameObject, float)> enemiesInRange, List<((int, int), GameObject, float)> alliesInRange);
}
