using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class AttackMethod : MonoBehaviour
{
    public bool isSpecial = false;
    public string animationName;
    public abstract IEnumerator Attack(Unit self, List<Unit> target, float speed);
}
