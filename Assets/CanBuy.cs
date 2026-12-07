using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CanBuy : MonoBehaviour
{
    public HireUnit hireUnit;
    private Outline outline;
    private void Start()
    {
        outline = GetComponentInChildren<Outline>();
    }

    private void OnMouseOver()
    {
        outline.enabled = true;
        if (hireUnit.CanAfford())
        {
            outline.OutlineColor = Color.green;
        } else
        {
            outline.OutlineColor = Color.red;
        }
    }
    private void OnMouseExit()
    {
        outline.enabled = false;
    }
    private void OnMouseDown()
    {
        if (hireUnit.CanAfford())
        {
            hireUnit.BuyUnit();
        }
    }
}
