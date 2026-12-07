using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthbarControl : MonoBehaviour
{
    [SerializeField] private GameObject healthbar, UI;
    [SerializeField] private float height = 2.2f;
    private Unit unit;
    private Slider slider, manaSlider, shieldSlider;
    public Color friendColour = Color.green, enemyColour = Color.red;
    public Image healthFill;
    public bool isFriend;
    private void Start()
    {
        UI = GameObject.Find("UI");
        unit = GetComponent<Unit>();
        healthbar = Instantiate(healthbar, transform);
        healthbar.transform.position += Vector3.up * height;
        shieldSlider = healthbar.GetComponent<Slider>();
        manaSlider = healthbar.transform.GetChild(0).GetComponent<Slider>();
        slider = healthbar.transform.GetChild(1).GetComponent<Slider>();
        if (isFriend)
        {
            SetFriend();
        } else
        {
            SetEnemy();
        }
    }
    void Update()
    {
        slider.value = unit.stats.curHealth / unit.stats.health;
        manaSlider.value = unit.stats.curMana / unit.stats.mana;
        shieldSlider.value = unit.stats.curShield / unit.stats.health;
        healthbar.transform.LookAt(Camera.main.transform, Vector3.up); //this pre much works
        healthbar.transform.eulerAngles -= Vector3.up * healthbar.transform.eulerAngles.y;
        healthbar.transform.eulerAngles += Vector3.right * 90;
    }
    public void SetFriend()
    {
        healthFill = healthbar.transform.GetChild(1).GetChild(1).GetChild(0).GetComponent<Image>();
        healthFill.color = friendColour;
    }
    public void SetEnemy()
    {
        healthFill = healthbar.transform.GetChild(1).GetChild(1).GetChild(0).GetComponent<Image>();
        healthFill.color = enemyColour;
    }
}
