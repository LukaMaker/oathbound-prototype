using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HireUnit : MonoBehaviour
{
    private TeamManager teamManager;
    private Transform unitHolder;
    public GameObject saleUnit;
    private GameObject heldUnit;
    public int cost;
    public TextMeshProUGUI priceTag;
    void Start()
    {
        teamManager = FindAnyObjectByType<TeamManager>();

        unitHolder = transform.GetChild(0);
        heldUnit = Instantiate(saleUnit, unitHolder);
        heldUnit.GetComponent<Unit>().enabled = false;
        heldUnit.AddComponent<CanBuy>().hireUnit = this;
        heldUnit.transform.localPosition = Vector3.zero;

        priceTag.text = cost.ToString();
    }
    public bool CanAfford()
    {
        if (teamManager.GetGold() >= cost)
        {
            return true;
        }
        return false;
    }
    public void BuyUnit()
    {
        teamManager.AddGold(-cost);
        teamManager.HireUnit(saleUnit);
        Destroy(heldUnit);
        priceTag.text = "HIRED";
    }
}
