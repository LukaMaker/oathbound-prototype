using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameController : MonoBehaviour
{
    public bool isCombat;
    public int remainingEnemies, remainingFriends;
    public TextMeshProUGUI fps;
    public GameObject knight, arbalist;
    public Dictionary<(int, int), Holder> holders = new Dictionary<(int, int), Holder>();
    private List<Unit> tickUnits = new List<Unit>();
    public int winGold;
    public List<GameObject> winItems;

    private IEnumerator FpsCounter()
    {
        fps.text = Mathf.RoundToInt(1 / Time.deltaTime).ToString();
        yield return new WaitForSeconds(1);
        StartCoroutine(FpsCounter());
    }
    public void unitDeath(Unit unit)
    {
        if (!unit.type.Contains("friend"))
        {
            remainingEnemies--;
        } else
        {
            remainingFriends--;
        }
    }
    public bool AddEnemy(int x, int z, GameObject unit)
    {
        unit.GetComponent<Unit>().type.Add("enemy");
        unit.GetComponent<Unit>().targets.Add("friend");
        bool output = AddUnit(x, z, unit);
        if (output)
        {
            remainingEnemies++;
        }
        return output;
    }
    public bool SummonEnemy(int x, int z, GameObject unit)
    {
        unit.GetComponent<Unit>().type.Add("enemy");
        unit.GetComponent<Unit>().targets.Add("friend");
        return SummonUnit(x, z, unit);
    }
    public void StartFight()
    {
        List<Holder> startingUnits = new List<Holder>();
        foreach (KeyValuePair<(int, int), Holder> pair in holders)
        {
            if (pair.Value.actor != null)
            {
                pair.Value.actor.GetComponent<Moveable>().active = false;
                startingUnits.Add(pair.Value);
            }
        }
        foreach (Holder holder in startingUnits)
        {
            tickUnits.Add(holder.actor.GetComponent<Unit>());
            StartCoroutine(holder.ExecuteLogic());
        }
        StartCoroutine(GameTick());
    }
    private IEnumerator GameTick() //4 ticks per second
    {
        yield return new WaitForSeconds(0.25f);
        foreach (Unit unit in tickUnits)
        {
            unit.OnTickEffect();
        }
        StartCoroutine(GameTick());
    }
    public bool AddUnit(int x, int z, GameObject unit)
    {
        if (!inBounds(x, z))
        {
            return false;
        }
        if (holders[(x, z)].actor == null)
        {
            if (unit.GetComponent<Unit>().type.Contains("friend"))
            {
                unit.GetComponent<HealthbarControl>().isFriend = true; 
                remainingFriends++;
            }
            else
            {
                unit.GetComponent<HealthbarControl>().isFriend = false;
            }
            holders[(x, z)].actor = unit;
            unit.transform.SetParent(holders[(x, z)].transform);
            unit.transform.localPosition = Vector3.up * 0.5f;
            return true;
        }
        return false;
    }
    public bool SummonUnit(int x, int z, GameObject unit)
    {
        if (!inBounds(x, z))
        {
            return false;
        }
        if (holders[(x, z)].actor == null)
        {
            if (unit.GetComponent<Unit>().type.Contains("friend"))
            {
                unit.GetComponent<HealthbarControl>().isFriend = true;
                remainingFriends++;
            } else
            {
                unit.GetComponent<HealthbarControl>().isFriend = false;
            }
            holders[(x, z)].actor = unit;
            unit.transform.SetParent(holders[(x, z)].transform);
            unit.transform.localPosition = Vector3.up * 0.5f;
            StartCoroutine(holders[(x, z)].ExecuteLogic());
            remainingEnemies++;
            return true;
        }
        return false;
    }
    private bool inBounds(int x, int z)
    {
        if (x >= 0 && x < 8 && z >= 0 && z < 8)
        {
            return true;
        } else
        {
            return false;
        }
    }
    public void AddUnit(GameObject unit)
    {
        foreach (KeyValuePair<(int, int), Holder> pair in holders)
        {
            if (pair.Value.actor == null)
            {
                if (unit.GetComponent<Unit>().type.Contains("friend"))
                {
                    remainingFriends++;
                }
                holders[pair.Key].actor = unit;
                unit.transform.SetParent(holders[pair.Key].transform);
                unit.transform.localPosition = Vector3.up * 0.5f;
                return;
            }
        }
        Destroy(unit); //if all slots are full
    }
    
    public (int, int) ClosestTarget(int x, int z, List<string> targets) //by default returns (0,0) if no targets
    {
        float distance = 0;
        (int, int) output = (-1, -1);
        foreach (KeyValuePair<(int, int), Holder> pair in holders)
        {
            if (pair.Value.actor != null)
            {
                if (targets.Contains(pair.Value.actor.GetComponent<Unit>().type[0]))
                {
                    float newDistance = Mathf.Pow((x - pair.Key.Item1) * (x - pair.Key.Item1) + (z - pair.Key.Item2) * (z - pair.Key.Item2), 0.5f);
                    if ((newDistance < distance && newDistance != 0) || distance == 0) //wont pick itself
                    {
                        distance = newDistance;
                        output = (pair.Key.Item1, pair.Key.Item2);
                    }
                }
            }
        }
        return output;
    }
    public Holder MoveCloser((int, int) start, (int, int) end) //check for closest empty spot (if no where closer returns the original holder)
    {
        float shortestDist = Mathf.Pow((start.Item1 - end.Item1) * (start.Item1 - end.Item1) + (start.Item2 - end.Item2) * (start.Item2 - end.Item2), 0.5f);
        Holder newHolder = holders[start];
        if (holders.ContainsKey((start.Item1 + 1, start.Item2)))
        {
            if (holders[(start.Item1 + 1, start.Item2)].actor == null)
            {
                if (Mathf.Pow((start.Item1 - end.Item1 + 1) * (start.Item1 - end.Item1 + 1) + (start.Item2 - end.Item2) * (start.Item2 - end.Item2), 0.5f) < shortestDist)
                {
                    shortestDist = Mathf.Pow((start.Item1 - end.Item1 + 1) * (start.Item1 - end.Item1 + 1) + (start.Item2 - end.Item2) * (start.Item2 - end.Item2), 0.5f);
                    newHolder = holders[(start.Item1 + 1, start.Item2)];
                }
            }
        }
        if (holders.ContainsKey((start.Item1 - 1, start.Item2)))
        {
            if (holders[(start.Item1 - 1, start.Item2)].actor == null)
            {
                if (Mathf.Pow((start.Item1 - end.Item1 - 1) * (start.Item1 - end.Item1 - 1) + (start.Item2 - end.Item2) * (start.Item2 - end.Item2), 0.5f) < shortestDist)
                {
                    shortestDist = Mathf.Pow((start.Item1 - end.Item1 - 1) * (start.Item1 - end.Item1 - 1) + (start.Item2 - end.Item2) * (start.Item2 - end.Item2), 0.5f);
                    newHolder = holders[(start.Item1 - 1, start.Item2)];
                }
            }
        }
        if (holders.ContainsKey((start.Item1, start.Item2+1)))
        {
            if (holders[(start.Item1, start.Item2 + 1)].actor == null)
            {
                if (Mathf.Pow((start.Item1 - end.Item1) * (start.Item1 - end.Item1) + (start.Item2 - end.Item2 + 1) * (start.Item2 - end.Item2 + 1), 0.5f) < shortestDist)
                {
                    shortestDist = Mathf.Pow((start.Item1 - end.Item1) * (start.Item1 - end.Item1) + (start.Item2 - end.Item2 + 1) * (start.Item2 - end.Item2 + 1), 0.5f);
                    newHolder = holders[(start.Item1, start.Item2 + 1)];
                }
            }
        }
        if (holders.ContainsKey((start.Item1, start.Item2 - 1)))
        {
            if (holders[(start.Item1, start.Item2 - 1)].actor == null)
            {
                if (Mathf.Pow((start.Item1 - end.Item1) * (start.Item1 - end.Item1) + (start.Item2 - end.Item2 - 1) * (start.Item2 - end.Item2 - 1), 0.5f) < shortestDist)
                {
                    shortestDist = Mathf.Pow((start.Item1 - end.Item1) * (start.Item1 - end.Item1) + (start.Item2 - end.Item2 - 1) * (start.Item2 - end.Item2 - 1), 0.5f);
                    newHolder = holders[(start.Item1, start.Item2 - 1)];
                }
            }
        }

        GameObject oldActor = holders[start].actor;
        holders[start].actor = null;
        oldActor.transform.parent = newHolder.transform;
        newHolder.actor = oldActor;

        return newHolder;
    }
    public List<((int, int), GameObject, float)> TargetsInRange(int x, int z, List<string> targets, float range)
    {
        List<((int, int), GameObject, float)> output = new List<((int, int), GameObject, float)>();
        foreach (KeyValuePair<(int, int), Holder> pair in holders)
        {
            if (pair.Value.actor != null)
            {
                if (targets.Contains(pair.Value.actor.GetComponent<Unit>().type[0]))
                {
                    float newDistance = Mathf.Pow((x - pair.Key.Item1) * (x - pair.Key.Item1) + (z - pair.Key.Item2) * (z - pair.Key.Item2), 0.5f);
                    if (newDistance <= range)// && newDistance != 0) //wont pick itself    CAN PICK ITSELF (FORHEALING AND BUFFS)
                    {
                        output.Add(((pair.Key.Item1, pair.Key.Item2), pair.Value.actor, newDistance));
                    }
                }
            }
        }
        return output;
    }
}
