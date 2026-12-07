using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float speed;
    public Vector3 target;
    private List<Box> boxes = new List<Box>();
    public List<Vector3> nodes = new List<Vector3>();
    public List<int>[] roads;
    private float[] distance;
    private int[] pred;
    private List<Vector3> route = new List<Vector3>();
    public Vector3 enemy;
    void Start()
    {
        nodes.Add(transform.position);
        nodes.Add(enemy);
        foreach (Node nodeHolder in FindObjectsByType<Node>(FindObjectsSortMode.None))
        {
            boxes.Add(new Box(nodeHolder.nodes[0], nodeHolder.nodes[1], nodeHolder.nodes[2], nodeHolder.nodes[3]));
            foreach (Vector3 node in nodeHolder.nodes)
            {
                nodes.Add(node);
            }
        }

        distance = new float[nodes.Count];
        pred = new int[nodes.Count];
        roads = new List<int>[nodes.Count];
        for (int i = 0; i < distance.Length; i++)
        {
            distance[i] = Mathf.Infinity;
            pred[i] = -1;
        }
        distance[0] = 0;
        print("hi");
        InitializeRoads();
        GenerateRoute(0, 1);
    }
    private void InitializeRoads()
    {
        roads = new List<int>[nodes.Count];
        for (int i = 0; i < nodes.Count; i++)
        {
            roads[i] = new List<int>();
            for (int j = 0; j < nodes.Count; j++)
            {
                bool collision = false;
                foreach (Box box in boxes)
                {
                    if (box.Collides(nodes[i], nodes[j]))
                    {
                        collision = true;
                        break;
                    }
                }
                if (!collision)
                {
                    roads[i].Add(j);
                }
            }
        }
    }
    List<(int, int, float)> curRoads;
    private void GenerateRoute(int start, int end)
    {
        List<int> done = new List<int>();
        done.Add(start);
        distance[start] = 0;
        curRoads = new List<(int, int, float)>();
        foreach (int destination in roads[start])
        {
            if (!done.Contains(destination))
            {
                curRoads.Add((start, destination, (nodes[destination] - nodes[start]).magnitude));
            }
        }
        done.Add(start);
        while (curRoads.Count > 0)
        {
            print(done.Count);
            int smallestRoad = ClosestRoad();
            int e = curRoads[smallestRoad].Item2, s = curRoads[smallestRoad].Item1;
            if (distance[e] > distance[s] + curRoads[smallestRoad].Item3)
            {
                distance[e] = distance[s] + curRoads[smallestRoad].Item3;
                pred[e] = curRoads[smallestRoad].Item1;
                curRoads.RemoveAt(smallestRoad);
                foreach (int destination in roads[e])
                {
                    if (!done.Contains(destination))
                    {
                        curRoads.Add((start, destination, (nodes[destination] - nodes[start]).magnitude));
                    }
                }
            }
            done.Add(e);
        }
        route = new List<Vector3>();
        int i = end;
        while (i != -1)
        {
            route.Add(nodes[i]);
            i = pred[i];
        }
        target = route[route.Count - 1];
    }
    private int ClosestRoad()
    {
        float smallest = curRoads[0].Item3;
        int index = 0;
        for (int i = 0; i < curRoads.Count; i++)
        {
            if (curRoads[i].Item3 < smallest)
            {
                smallest = curRoads[i].Item3;
                index = i;
            }
        }
        return index;
    }
    void Update()
    {
        if ((target - transform.position).magnitude >= 0.1f)
        {
            transform.position += Time.deltaTime * speed * (target - transform.position) / (target - transform.position).magnitude;
        } else
        {
            if (route.Count == 1)
            {
                print("finish");
            } else if (route.Count > 0)
            {
                route.RemoveAt(route.Count-1);
                target = route[route.Count-1];
            }
        }
    }
}
