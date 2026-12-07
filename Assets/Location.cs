using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Location : MonoBehaviour
{
    public string type;
    public int difficulty;
    public MapControl mapControl;
    public int id;
    public List<Location> nextLocations;
    [SerializeField] private AudioClip click;

    private void Start()
    {
        GetComponent<Button>().onClick.AddListener(EnterLocation);
    }

    private void EnterLocation()
    {
        FindAnyObjectByType<SFXPlayer>().PlayClip(click, Random.Range(0.8f, 1.2f));
        mapControl.EnterLocation(type, difficulty, id);
    }
}
