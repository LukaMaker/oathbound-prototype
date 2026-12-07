using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnitViewable : MonoBehaviour
{
    private GameObject mouse;
    private Mouse mouseComp;
    private Unit unit;
    private void Start()
    {
        mouse = GameObject.Find("Mouse");
        mouseComp = mouse.GetComponent<Mouse>();
        unit = GetComponent<Unit>();
    }
    private void OnMouseEnter()
    {
        mouseComp.selectedUnit = unit;
    }
    private void OnMouseExit()
    {
        mouseComp.selectedUnit = null;
    }
}
