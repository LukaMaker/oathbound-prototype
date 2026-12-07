using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UnitView : MonoBehaviour
{
    private Unit selectedUnit;
    [SerializeField] private GameObject menu;
    [SerializeField] private TextMeshProUGUI unitName, health, mana, shield, armour, moveSpeed, attDmg, attSpd, attRange, spScaling, spSpd, spRange;
    public bool selected = false;
    [SerializeField] private GameObject itemMenu, itemHolder;
    private List<GameObject> items = new List<GameObject>();
    [SerializeField] private Transform firstItem;
    [SerializeField] private int width, height;
    private void Start()
    {
        InitializeItems();
        menu.SetActive(false);
        itemMenu.SetActive(false);
    }
    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (selectedUnit)
            {
                UpdateItems();
            }
        }
    }
    private void InitializeItems()
    {
        for (int j = 0; j < height; j++)
        {
            for (int i = 0; i < width; i++)
            {
                items.Add(Instantiate(itemHolder, firstItem.position + new Vector3(i, -j, 0) * 96 + new Vector3(48, -48, 0), Quaternion.identity, itemMenu.transform));
                items[items.Count - 1].GetComponent<Button>().enabled = false;
            }
        }
    }
    public void SelectUnit(Unit unit)
    {
        selected = true;
        menu.SetActive(true);
        itemMenu.SetActive(true);
        selectedUnit = unit;
        unitName.text = unit.unitName;
        UpdateItems();
        StartCoroutine(UpdateInfo());
    }
    public void DeselectUnit()
    {
        selected = false;
        selectedUnit = null;
        menu.SetActive(false);
        itemMenu.SetActive(false);
    }
    private IEnumerator UpdateInfo()
    {
        UnitStats stats = selectedUnit.stats;
        health.text = "Health: " + RoundFloatToString(stats.curHealth, 1) + "/" + RoundFloatToString(stats.health, 1);
        mana.text = "Mana: " + stats.curMana.ToString() + "/" + stats.mana.ToString();
        shield.text = "Shield: " + RoundFloatToString(stats.curShield, 1);
        armour.text = "Armour: " + RoundFloatToString(stats.armour, 1);
        moveSpeed.text = "Movement Speed: " + RoundFloatToString(stats.moveSpeed, 2);
        attDmg.text = "Attack Damage: " + RoundFloatToString(stats.attackDamage, 1);
        attSpd.text = "Attack Speed: " + RoundFloatToString(stats.attackSpeed, 2);
        attRange.text = "Attack Range: " + RoundFloatToString(stats.range, 1);
        spScaling.text = "Special Scaling: " + RoundFloatToString(stats.spScale, 2);
        spSpd.text = "Special Speed: " + RoundFloatToString(stats.spSpeed, 2);
        spRange.text = "Special Range: " + RoundFloatToString(stats.spRange, 1);
        yield return new WaitForSeconds(0.1f); //refreshes necessary info every 0.1s
        if (selectedUnit != null)
        {
            StartCoroutine(UpdateInfo());
        }
    }
    private void UpdateItems()
    {
        RefreshItems();
        List<GameObject> unitItems = selectedUnit.GetComponent<ItemController>().GetItems();
        for (int i = 0; i < unitItems.Count; i++)
        {
            items[i].GetComponent<ItemHolder>().SetItem(unitItems[i], unitItems[i].GetComponent<Item>().GetCount());
        }
    }
    private void RefreshItems()
    {
        foreach (GameObject item in items)
        {
            item.GetComponent<ItemHolder>().SetItem(null, 0);
        }
    }
    private string RoundFloatToString(float number, int decimals)
    {
        float cur = Mathf.Pow(10, decimals) * number;
        cur = Mathf.Round(cur);
        cur /= Mathf.Pow(10, decimals);
        return cur.ToString();
    }
}
