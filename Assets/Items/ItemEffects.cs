using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public abstract class ItemEffects : MonoBehaviour
{
    public int count = 1;
    public TargetMethod targetMethod;
    public abstract void TriggerEffect(Unit unit, Holder holder);
    
}
