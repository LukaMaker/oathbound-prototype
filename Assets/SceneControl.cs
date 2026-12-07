using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneControl : MonoBehaviour
{
    public List<string> rooms; 
    private List<(string, float)> availableRooms = new List<(string, float)>();
    public TeamManager teamManager;
    public MapControl mapControl;
    private UnitView unitView;
    private ItemView itemView;
    private BackpackController backpackController;
    [SerializeField] private AudioClip click;
    void Start()
    {
        foreach (string room in rooms)
        {
            availableRooms.Add((room, 1)); //everything equally weighted
        }

        DontDestroyOnLoad(gameObject);
        teamManager = GetComponent<TeamManager>();
        unitView = FindAnyObjectByType<UnitView>();
        itemView = FindAnyObjectByType<ItemView>();
        backpackController = FindAnyObjectByType<BackpackController>();
    }

    public void LoadNextScene(string name, int difficulty, bool isBoss)
    {
        FindAnyObjectByType<SFXPlayer>().PlayClip(click, Random.Range(0.8f, 1.2f));
        //load ui stuff
        backpackController.EnableBackpack();

        SceneManager.LoadScene(name);
        StartCoroutine(teamManager.LoadStuff(difficulty, isBoss));
    }
    public void LoadMap()
    {
        FindAnyObjectByType<SFXPlayer>().PlayClip(click, Random.Range(0.8f, 1.2f));
        //close ui stuff
        unitView.DeselectUnit();
        itemView.AddItemHolder(null);
        backpackController.DisableBackpack();

        SceneManager.LoadScene("Map");
        mapControl.StartCoroutine(mapControl.FindMap());
    }
    public void LoadMenu()
    {
        FindAnyObjectByType<SFXPlayer>().PlayClip(click, Random.Range(0.8f, 1.2f));
        //close ui stuff
        unitView.DeselectUnit();
        itemView.AddItemHolder(null);
        backpackController.DisableBackpack();

        SceneManager.LoadScene("MainMenu");
    }
}
