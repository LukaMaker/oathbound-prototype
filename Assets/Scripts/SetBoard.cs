using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetBoard : MonoBehaviour
{
    public GameObject holder;
    public int width, height;
    public Vector3 startPos;
    void Start()
    {
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                GameObject curHolder = Instantiate(holder, startPos + new Vector3(i, 0, j), Quaternion.identity, transform);
                curHolder.GetComponent<Holder>().x = i;
                curHolder.GetComponent<Holder>().z = j;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
