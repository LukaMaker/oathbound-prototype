using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestUnit : MonoBehaviour
{
    public bool isFriend;
    public float unitSize = 1, range, moveSpeed, health = 3, damage = 1, attpsec = 1;
    public float enemyDist = Mathf.Infinity;
    public Controller controller;
    public Vector3 target;
    void Start()
    {
        if (!isFriend)
        {
            GetComponent<SpriteRenderer>().color = Color.black;
        }
    }

    void Update()
    {
        
    }
}
