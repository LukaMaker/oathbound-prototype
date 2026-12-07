using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class UnitStats
{
    public float baseHealth, baseAttackSpeed, baseAttackDamage, baseMoveSpeed, baseArmour, baseRange, baseMana, baseSpScale, baseSpRange, baseSpSpeed;
    public float health, curHealth, healthRegen, attackSpeed, attackDamage, 
        moveSpeed, armour, range, mana, curMana, spScale, spRange, spSpeed, curShield;
    public void Initialize()
    {
        health = baseHealth; curHealth = baseHealth; healthRegen = 0; attackSpeed = baseAttackSpeed; attackDamage = baseAttackDamage;
        moveSpeed = baseMoveSpeed; armour = baseArmour; range = baseRange; mana = baseMana; spScale = baseSpScale; spRange = baseSpRange; spSpeed = baseSpSpeed; curShield = 0;
    }
}
public class Unit : MonoBehaviour
{
    public string unitName;

    public TargetMethod primaryTarget, specialTarget;
    public AttackMethod primaryAttack, specialAttack;
    public SkinnedMeshRenderer skinnedMesh;
    public Material normal, damaged;
    public UnitStats stats;
    public List<string> type;
    public List<string> targets;
    private bool running = false;
    private ItemController itemController;

    public Transform weapon, weaponIdle, weaponAttack;
    public Holder holder;
    private UnitAnimations unitAnimation;
    private IEnumerator curAttack;
    private bool attacking = false;
    private void Awake()
    {
        if (!unitAnimation)
        {
            unitAnimation = gameObject.AddComponent<UnitAnimations>();
        }
        itemController = GetComponent<ItemController>();
        specialAttack.isSpecial = true;
        RefreshStats(true);
    }
    public void RefreshStats(bool heal)
    {
        float curHp = stats.health * GetHpRatio();

        stats.Initialize();
        stats.curHealth = curHp;

        itemController.PassiveEffects();

        if (heal || stats.curHealth > stats.health) { stats.curHealth = stats.health; }
    }
    private void AimAt(Vector3 position)
    {
        float angle = Mathf.Atan2(position.z - transform.position.z, -position.x + transform.position.x) * Mathf.Rad2Deg;
        angle -= 90;
        transform.eulerAngles = new Vector3(transform.eulerAngles.x, angle, transform.eulerAngles.z);
    }

    private void FixedUpdate()
    {
        if (Mathf.Abs(transform.localPosition.x) < 0.05f * stats.moveSpeed && Mathf.Abs(transform.localPosition.z) < 0.05f * stats.moveSpeed)
        {
            if (!attacking)
            {
                transform.localPosition = new Vector3(0, transform.localPosition.y, 0); //arrived
                running = false;
            }
        } else
        {
            unitAnimation.StartAnimation("Run", stats.moveSpeed);
            if (!running)
            {
                AimAt(transform.parent.position);
                running = true;
            }
            if (new Vector3(transform.localPosition.x, 0, transform.localPosition.z).magnitude != 0)
            {
                transform.position -= (new Vector3(transform.localPosition.x, 0, transform.localPosition.z) / new Vector3(transform.localPosition.x, 0, transform.localPosition.z).magnitude) * stats.moveSpeed * Time.fixedDeltaTime;
            }
        }
    }
    public IEnumerator Attack(List<Unit> targets)
    {
        attacking = true;
        if (stats.curShield == 0) { GainMana(10); }

        if (targets.Count > 0)
        {
            AimAt(targets[0].transform.position);
        }
        unitAnimation.StartAnimation(primaryAttack.animationName, stats.attackSpeed);

        if (weapon)
        {
            weapon.parent = weaponAttack;
            weapon.transform.localPosition = Vector3.zero;
            weapon.transform.localEulerAngles = Vector3.zero;
        }
        curAttack = primaryAttack.Attack(this, targets, stats.attackSpeed);
        yield return curAttack;
        if (weapon)
        {
            weapon.parent = weaponIdle;
            weapon.transform.localPosition = Vector3.zero;
            weapon.transform.localEulerAngles = Vector3.zero;
        }
        attacking = false;
    }
    public IEnumerator Special(List<Unit> targets)
    {
        attacking = true;
        stats.curMana = 0;

        if (targets.Count > 0)
        {
            AimAt(targets[0].transform.position);
        }
        unitAnimation.StartAnimation(specialAttack.animationName, stats.spSpeed);

        if (weapon)
        {
            weapon.parent = weaponAttack;
            weapon.transform.localPosition = Vector3.zero;
            weapon.transform.localEulerAngles = Vector3.zero;
        }
        curAttack = specialAttack.Attack(this, targets, stats.spSpeed);
        yield return curAttack;
        if (weapon)
        {
            weapon.parent = weaponIdle;
            weapon.transform.localPosition = Vector3.zero;
            weapon.transform.localEulerAngles = Vector3.zero;
        }
        attacking = false;
    }
    public void Heal(float amount)
    {
        stats.curHealth += amount;
        if (stats.curHealth > stats.health)
        {
            stats.curHealth = stats.health;
        }
    }
    public void AddShield(float amount)
    {
        stats.curShield += amount;
    }
    public void AddArmour(float amount)
    {
        stats.armour += amount;
    }
    public float Damage(float damage)
    {
        float damageTaken = 0;
        damage *= 1 / (1 + (stats.armour / 10)); //every 10 armour is another effective baseHp bar, eg. 10 armour is 2x hp, 20 armour is 3x hp.
        stats.curShield -= damage;
        if (stats.curShield < 0)
        {
            GainMana(5); //only gain mana if losing hp not shield
            damageTaken = -stats.curShield;
            stats.curHealth += stats.curShield;
            stats.curShield = 0;
        }
        if (stats.curHealth <= 0)
        {
            Death();
        }
        else
        {
            StartCoroutine(DamageFlash());
        }
        return damageTaken;
    }
    private IEnumerator DamageFlash()
    {
        skinnedMesh.material = damaged;
        yield return new WaitForSeconds(0.075f);
        skinnedMesh.material = normal;
    }
    public void GainMana(float amount)
    {
        stats.curMana += amount;
        if (stats.curMana > stats.mana)
        {
            stats.curMana = stats.mana;
        }
    }
    private void Death()
    {
        transform.parent.GetComponent<Holder>().controller.unitDeath(this);
        transform.parent.GetComponent<Holder>().StopAllCoroutines();
        StopAllCoroutines();
        transform.parent.GetComponent<Holder>().actor = null;
        Destroy(gameObject);
    }
    public float GetHpRatio()
    {
        return stats.curHealth / stats.health;
    }
    public void OnTickEffect()
    {
        itemController.TickEffects();
    }
}
