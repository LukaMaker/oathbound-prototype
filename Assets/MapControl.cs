using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MapControl : MonoBehaviour
{
    private List<Location> map;
    private List<bool> cleared;
    private int lastCleared = 0;
    private List<Location> nextLocations;
    [SerializeField] private SceneControl sceneManager;
    public void ResetMap()
    {
        cleared = null;
        lastCleared = -1;
    }
    public IEnumerator FindMap()
    {
        yield return new WaitForSeconds(0.1f);
        map = FindObjectOfType<MapList>().locations;
        if (cleared == null)
        {
            //first time on map
            cleared = new List<bool>(new bool[map.Count]);
        }
        //update map
        if (lastCleared == -1)
        {
            nextLocations = new List<Location>();
            nextLocations.Add(map[0]);
        }
        else
        {
            nextLocations = map[lastCleared].nextLocations;
        }

        if (nextLocations.Count == 0)
        {
            //finished screen
            yield return sceneManager.teamManager.endWinScreen();
        }

        foreach (Location location in map)
        {
            if (!nextLocations.Contains(location))
            {
                location.GetComponent<Button>().interactable = false;
                if (!cleared[location.id])
                {
                    //makes look unexplored still
                    ColorBlock col = location.GetComponent<Button>().colors;
                    col.disabledColor = col.normalColor;
                    location.GetComponent<Button>().colors = col;
                }
            } else
            {
                location.mapControl = this;
            }
        }
    }
    public void EnterLocation(string type, int difficulty, int id)
    {
        cleared[id] = true; //considers cleared as soon as you enter from the map
        lastCleared = id;

        if (type.Equals("enemy"))
        {
            sceneManager.LoadNextScene("enemy", difficulty, false);
        } else if (type.Equals("merchant"))
        {
            sceneManager.LoadNextScene("Merchunt", difficulty, false);
        }
        else if (type.Equals("boss"))
        {
            sceneManager.LoadNextScene("enemy", difficulty, true);
        }
    }
}
