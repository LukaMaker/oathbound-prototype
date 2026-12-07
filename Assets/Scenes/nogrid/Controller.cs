using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Controller : MonoBehaviour
{
    private List<TestUnit> units = new List<TestUnit>();
    private List<List<int>> losUnits = new List<List<int>>();
    void Start()
    {
        int count = 0;
        foreach (TestUnit unit in FindObjectsByType<TestUnit>(FindObjectsSortMode.None))
        {
            unit.controller = this;
            losUnits.Add(new List<int>());
            //losUnits[count].Add(count);
            units.Add(unit);
            count++;
        }
        StartCoroutine(kk());
    }
    private void UpdateLos()
    {
        for (int i = 0; i < losUnits.Count; i++)
        {
            losUnits[i] = new List<int>();
            //losUnits[i].Add(i);
            //for each unit
            List<(float, float)> takenAngle = new List<(float, float)>();
            List<int> takenPointer = new List<int>();
            for (int j = 0; j < units.Count; j++)
            {
                if (i == j) { continue; }
                float angle = GetAngle(units[i].transform.position, units[j].transform.position);
                int index = InRange(takenAngle, angle);
                if (index == -1)
                {
                    takenAngle.Add(GetRange(units[i], units[j]));
                    takenPointer.Add(j);
                    losUnits[i].Add(j);
                } else
                {
                    (float, float) newRange = GetRange(units[i], units[j]);
                    if (GetDistance(units[i].transform.position, units[j].transform.position) < GetDistance(units[i].transform.position, units[takenPointer[index]].transform.position)) //if closer
                    {
                        takenAngle[index] = newRange;
                        losUnits[i].Remove(takenPointer[index]);
                        losUnits[i].Add(j);
                        takenPointer[index] = j;
                    }
                }
            }
        }
    }
    private float GetAngle(Vector3 s, Vector3 e)
    {
        return (Mathf.Atan2(e.y - s.y, e.x - s.x) * Mathf.Rad2Deg + 3600) % 360;
    }
    private float GetDistance(Vector3 s, Vector3 e)
    {
        return (s - e).magnitude;
    }
    private (float, float) GetRange(TestUnit start, TestUnit end)
    {
        float distance = (start.transform.position - end.transform.position).magnitude;
        float semiCircle = Mathf.PI * distance;
        float accrossDist = start.unitSize + end.unitSize;
        float angleAccross = 180 * accrossDist / semiCircle;
        return ((GetAngle(start.transform.position, end.transform.position) - angleAccross + 3600)%360, (GetAngle(start.transform.position, end.transform.position) + angleAccross + 3600) %360);
    }
    private int InRange(List<(float, float)> takenAngle, float angle) //returns the pair if in range
    {
        int index = -1;
        foreach ((float, float) range in takenAngle)
        {
            index++;
            if (range.Item1 < range.Item2)
            {
                //right way up
                if (angle > range.Item1 && angle < range.Item2)
                {
                    return index;
                }
            } else
            {
                if (angle > range.Item1 && angle < 360)
                {
                    return index;
                }
                if (angle < range.Item2 && angle > 0)
                {
                    return index;
                }
            }
        }
        return -1;
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            Play();
        }
    }
    private IEnumerator kk()
    {
        //print(1 / Time.deltaTime);
        UpdateLos();
        //print(units[0].name + " sees:");
        //foreach (int num in losUnits[0])
        //{
        //    print(units[num].name);
        //}
        UnitPaths();
        yield return new WaitForSeconds(1);
        StartCoroutine(kk());
    }
    private void UnitPaths()
    {
        for (int i = 0; i < units.Count; i++)
        {
            List<int> enemiesInRange = new List<int>();
            foreach (int los in losUnits[i])
            {
                if (GetDistance(units[los].transform.position, units[i].transform.position) < units[i].enemyDist && units[i].isFriend != units[los].isFriend)
                {
                    units[i].enemyDist = GetDistance(units[los].transform.position, units[i].transform.position);
                    units[i].target = units[los].transform.position;
                }
            }
            //units[i].enemyDist = Mathf.Min()
        }
    }
    private void Play()
    {

    }
}
