using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestAnimation : MonoBehaviour
{
    public string animationName;
    void Start()
    {
        GetComponent<Animator>().Play(animationName);
    }
}
