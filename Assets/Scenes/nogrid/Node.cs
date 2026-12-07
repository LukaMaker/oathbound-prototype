using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Node : MonoBehaviour
{
    public Vector3[] nodes = new Vector3[4];
    private void Awake()
    {
        nodes[0] = transform.position + new Vector3(-transform.localScale.x/2 - 0.5f, -transform.localScale.y/2 - 0.5f, 0);
        nodes[1] = transform.position + new Vector3(transform.localScale.x / 2 + 0.5f, -transform.localScale.y / 2 - 0.5f, 0);
        nodes[2] = transform.position + new Vector3(-transform.localScale.x / 2 - 0.5f, transform.localScale.y / 2 + 0.5f, 0);
        nodes[3] = transform.position + new Vector3(transform.localScale.x / 2 + 0.5f, transform.localScale.y / 2 + 0.5f, 0);
    }
}
