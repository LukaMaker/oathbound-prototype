using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Holder : MonoBehaviour
{
    private Mouse mouse;
    public GameController controller;
    public GameObject actor;
    public int x, z;

    public Outline outline;

    void Start()
    {
        outline.enabled = false;
        mouse = FindAnyObjectByType<Mouse>();
        controller = transform.parent.GetComponent<GameController>();
        controller.holders[(x, z)] = this;
    }
    private void OnMouseEnter()
    {
        if (mouse.carrying == 1)
        {
            if (actor == null) //can only move if empty
            {
                if (z < 4) //can only place on first half of the field
                {
                    outline.enabled = true;
                    mouse.curHolder = this;
                }
            }
        }
    }
    private void OnMouseExit()
    {
        outline.enabled = false;
        mouse.curHolder = null;
    }

    public IEnumerator ExecuteLogic()
    {
        if (actor != null)
        {
            List<Unit> targets = new List<Unit>();
            Unit unit = actor.GetComponent<Unit>();
            //assumes attack closest target
            (int, int) nearestEnemy = controller.ClosestTarget(x, z, unit.targets); //if within range is always determined by nearest enemy
            (int, int) nearestAlly = controller.ClosestTarget(x, z, unit.type);
            if (nearestEnemy == (-1, -1))
            {
                //standby until enemy spawns
                yield return new WaitUntil(() => controller.ClosestTarget(x, z, unit.targets) != (-1, -1));
            }
            if (unit.stats.curMana < unit.stats.mana)
            { //basic attack
                if (Mathf.Pow((x - nearestEnemy.Item1) * (x - nearestEnemy.Item1) + (z - nearestEnemy.Item2) * (z - nearestEnemy.Item2), 0.5f) <= unit.stats.range)
                {
                    unit.holder = this;
                    List<((int, int), GameObject, float)> enemiesInRange = controller.TargetsInRange(x, z, unit.targets, unit.stats.range);
                    List<((int, int), GameObject, float)> alliesInRange = controller.TargetsInRange(x, z, unit.type, unit.stats.range);

                    yield return unit.Attack(unit.primaryTarget.GetTargets(enemiesInRange, alliesInRange));
                    StartCoroutine(ExecuteLogic());
                }
                else
                {
                    //reposition
                    Holder nextSpot = controller.MoveCloser((x, z), (nearestEnemy.Item1, nearestEnemy.Item2));
                    //unit.GetComponent<Animator>().Play("Run");
                    unit.holder = nextSpot;
                    yield return new WaitForSeconds(1 / unit.stats.moveSpeed);
                    //unit.GetComponent<Animator>().Play("Idle"); //should fix running on the spot
                    StartCoroutine(nextSpot.ExecuteLogic());
                }
            }
            else //do special
            {
                if (Mathf.Pow((x - nearestEnemy.Item1) * (x - nearestEnemy.Item1) + (z - nearestEnemy.Item2) * (z - nearestEnemy.Item2), 0.5f) <= unit.stats.spRange)
                {
                    unit.holder = this;
                    List<((int, int), GameObject, float)> enemiesInRange = controller.TargetsInRange(x, z, unit.targets, unit.stats.spRange);
                    List<((int, int), GameObject, float)> alliesInRange = controller.TargetsInRange(x, z, unit.type, unit.stats.spRange);
                    yield return unit.Special(unit.specialTarget.GetTargets(enemiesInRange, alliesInRange));
                    StartCoroutine(ExecuteLogic());
                }
                else
                {
                    //reposition
                    Holder nextSpot = controller.MoveCloser((x, z), (nearestEnemy.Item1, nearestEnemy.Item2));
                    unit.holder = nextSpot;
                    //unit.GetComponent<Animator>().Play("Run");
                    yield return new WaitForSeconds(1 / unit.stats.moveSpeed);
                    //unit.GetComponent<Animator>().Play("Idle"); //should fix running on the spot
                    StartCoroutine(nextSpot.ExecuteLogic());
                }
            }
        }
        yield return 0;
    }
    public List<Unit> GetUnits(TargetMethod targetMethod)
    {
        Unit unit = actor.GetComponent<Unit>();
        List<((int, int), GameObject, float)> enemiesInRange = controller.TargetsInRange(x, z, unit.targets, unit.stats.range);
        List<((int, int), GameObject, float)> alliesInRange = controller.TargetsInRange(x, z, unit.type, unit.stats.range);
        return targetMethod.GetTargets(enemiesInRange, alliesInRange);
    }
}
