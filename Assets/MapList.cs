using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MapList : MonoBehaviour
{
    public List<Location> locations;
    private void Start()
    {
        for (int i = 0; i < locations.Count; i++)
        {
            locations[i].id = i;
        }
    }
}
