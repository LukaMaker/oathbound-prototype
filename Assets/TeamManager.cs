using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TeamManager : MonoBehaviour
{
    private bool finished = false;
    private int gold;
    private GameController curRoomController;
    private EnemySpawner enemySpawner;
    public TextMeshProUGUI goldCount;
    public Button fightBtn;
    public GameObject knight, arbalist, cleric;
    public Dictionary<(int, int), GameObject> units = new Dictionary<(int, int), GameObject>();
    [SerializeField] private GameObject endScreen;
    [SerializeField] private TextMeshProUGUI endTitle, endRewards, continueText;
    private SceneControl sceneControl;
    [SerializeField] private AudioClip click;
    void Start()
    {
        sceneControl = GetComponent<SceneControl>();

        endScreen.SetActive(false);
        enemySpawner = GetComponent<EnemySpawner>();

        AddGold(250);
        InitializeFriendlyBoard();

        //AddMember(Instantiate(knight), (0, 0));
        //AddMember(Instantiate(arbalist), (5, 0));
        //AddMember(Instantiate(cleric), (3, 0));

        //StartCoroutine(LoadStuff(0, false));
        StartCoroutine(RestartGame());
    }
    public void HireUnit(GameObject unit)
    {
        GameObject newUnit = Instantiate(unit);
        (int, int) coords = AddMember(newUnit);
        newUnit = Instantiate(units[coords]);
        newUnit.SetActive(true);
        curRoomController.AddUnit(coords.Item1, coords.Item2, newUnit);
    }

    public IEnumerator LoadStuff(int difficulty, bool isBoss) //only called if not in map
    {
        yield return new WaitForSeconds(0.1f);
        curRoomController = FindAnyObjectByType<GameController>();

        fightBtn.gameObject.SetActive(true);

        fightBtn.interactable = true;
        fightBtn.onClick.RemoveAllListeners();
        SpawnTeam(curRoomController);
        if (curRoomController.isCombat)
        {
            //combat
            enemySpawner.SpawnEnemies(curRoomController, difficulty, isBoss);
            fightBtn.GetComponentInChildren<TextMeshProUGUI>().text = "FIGHT";
            fightBtn.onClick.AddListener(curRoomController.StartFight);
            fightBtn.onClick.AddListener(CombatStart);
        } else
        {
            //shop or encounter
            fightBtn.GetComponentInChildren<TextMeshProUGUI>().text = "MAP";
            fightBtn.onClick.AddListener(sceneControl.LoadMap);
        }
    }
    private void CombatStart()
    {
        FindAnyObjectByType<SFXPlayer>().PlayClip(click, Random.Range(0.8f, 1.2f));
        FindAnyObjectByType<SFXPlayer>().CombatMusic();
        fightBtn.interactable = false;
        StartCoroutine(AwaitFinish());
        StartCoroutine(AwaitLoss());
    }
    private IEnumerator AwaitLoss()
    {
        yield return new WaitUntil(() => curRoomController.remainingFriends <= 0);
        StopCoroutine(AwaitFinish());
        FindAnyObjectByType<SFXPlayer>().MainMusic();
        //fill in end screen stuff
        endTitle.text = "Defeat!";
        continueText.text = "Click to return to Main Menu";
        endRewards.text = "";
        endScreen.SetActive(true);
        fightBtn.gameObject.SetActive(false);
        Time.timeScale = 0;
        yield return new WaitUntil(() => Input.GetMouseButtonDown(0)); //press to continue
        Time.timeScale = 1;
        endScreen.SetActive(false);

        yield return RestartGame();
    }
    public IEnumerator RestartGame()
    {
        //reset stuff
        InitializeFriendlyBoard();
        BackpackController backpack = FindAnyObjectByType<BackpackController>();
        backpack.ClearBackpack();
        sceneControl.mapControl.ResetMap();

        sceneControl.LoadMenu();
        yield return new WaitUntil(() => GameObject.Find("START"));
        GameObject.Find("START").GetComponent<Button>().onClick.RemoveAllListeners();
        GameObject.Find("START").GetComponent<Button>().onClick.AddListener(sceneControl.LoadMap);
    }
    private IEnumerator AwaitFinish()
    {
        yield return new WaitUntil(() => curRoomController.remainingEnemies <= 0);
        StopCoroutine(AwaitLoss());
        FindAnyObjectByType<SFXPlayer>().MainMusic();

        //show end combat screen
        AddGold(curRoomController.winGold);
        //fill in end screen stuff
        endTitle.text = "Victory!";
        continueText.text = "Click to continue...";
        endRewards.text = "Gold: " + curRoomController.winGold + "\nItems:\n";
        BackpackController backpack = FindAnyObjectByType<BackpackController>();
        foreach (GameObject item in curRoomController.winItems)
        {
            backpack.DropInItem(item);
            endRewards.text += "<color=#" + ColorUtility.ToHtmlStringRGBA(backpack.GetRarityColours()[item.GetComponent<Item>().rarity]) + ">-" + item.GetComponent<Item>().internalName + "\n";
        }
        endScreen.SetActive(true);
        Time.timeScale = 0;
        yield return new WaitUntil(()=> Input.GetMouseButtonDown(0)); //press to continue
        Time.timeScale = 1;
        endScreen.SetActive(false);

        fightBtn.interactable = true;
        fightBtn.onClick.RemoveAllListeners();
        fightBtn.onClick.AddListener(sceneControl.LoadMap);
        fightBtn.GetComponentInChildren<TextMeshProUGUI>().text = "MAP";
    }
    public IEnumerator endWinScreen()
    {
        //fill in end screen stuff
        endTitle.text = "Victory!";
        continueText.text = "Click to return to Main Menu";
        endRewards.text = "";
        endScreen.SetActive(true);
        Time.timeScale = 0;
        yield return new WaitUntil(() => Input.GetMouseButtonDown(0)); //press to continue
        Time.timeScale = 1;
        endScreen.SetActive(false);

        yield return RestartGame();
    }
    public bool AddMember(GameObject unit, (int, int) coords)
    {
        if (units[coords] == null)
        {
            DontDestroyOnLoad(unit);
            unit.GetComponent<Moveable>().active = true;
            units[coords] = unit;
            unit.SetActive(false);
            unit.GetComponent<Unit>().type.Add("friend");
            unit.GetComponent<Unit>().targets.Add("enemy");
            return true;
        }
        return false;
    }
    public (int, int) AddMember(GameObject unit)
    {
        foreach (KeyValuePair<(int, int), GameObject> pair in units)
        {
            if (pair.Value == null)
            {
                DontDestroyOnLoad(unit);
                unit.GetComponent<Moveable>().active = true;
                units[pair.Key] = unit;
                unit.SetActive(false);
                unit.GetComponent<Unit>().type.Add("friend");
                unit.GetComponent<Unit>().targets.Add("enemy");
                return pair.Key;
            }
        }
        return (-1, -1);
    }
    public void MoveMember((int, int) pos1, (int, int) pos2)
    {
        units[pos2] = units[pos1];
        units[pos1] = null;
    }
    public void AddMemberItem(GameObject item, Holder holder)
    {
        units[(holder.x, holder.z)].GetComponent<ItemController>().AddItem(item);
    }
    private void SpawnTeam(GameController roomControl) //active passive items then heal everyone to full
    {
        foreach (KeyValuePair<(int, int), GameObject> pair in units)
        {
            if (pair.Value != null)
            {
                GameObject newUnit = Instantiate(pair.Value);
                newUnit.SetActive(true);
                newUnit.GetComponent<Unit>().enabled = true;
                roomControl.AddUnit(pair.Key.Item1, pair.Key.Item2, newUnit);
                newUnit.GetComponent<Unit>().enabled = true;
                newUnit.GetComponent<Unit>().RefreshStats(true);
            }
        }
    }

    private void InitializeFriendlyBoard()
    {
        for (int i = 0; i < 8; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                units[(i, j)] = null;
            }
        }
    }
    public void AddGold(int amount)
    {
        gold += amount;
        goldCount.text = "Gold: " + gold.ToString();
    }
    public int GetGold()
    {
        return gold;
    }
}
