using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemHolder : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public GameObject heldItem;
    public int count;
    [SerializeField] private Image itemImage, rarity;
    [SerializeField] private TextMeshProUGUI amount;
    private Button button;
    private Mouse mouse;
    [SerializeField] private Color normal, select, holding;
    [SerializeField] private Color defaultRarity;
    public List<Color> rarityColours;
    private bool mouseOver;
    private ItemView itemView;
    [SerializeField] private AudioClip click;
    private void Awake()
    {
        itemView = FindAnyObjectByType<ItemView>();
        mouse = FindAnyObjectByType<Mouse>();
        button = GetComponent<Button>();
        button.onClick.AddListener(PickUp);
        button.enabled = false;
        rarity.color = defaultRarity;
    }
    public void AddItem(GameObject item)
    {
        if (heldItem == null)
        {
            button.enabled = true;
            heldItem = item;
            itemImage.sprite = heldItem.GetComponent<Item>().itemSprite;
            rarity.color = rarityColours[heldItem.GetComponent<Item>().rarity];
            itemImage.enabled = true;
        }
        count++;
        amount.text = "x" + count;
    }
    public void SetItem(GameObject item, int num)
    {
        if (num > 0)
        {
            heldItem = item;
            itemImage.sprite = heldItem.GetComponent<Item>().itemSprite;
            rarity.color = rarityColours[heldItem.GetComponent<Item>().rarity];
            itemImage.enabled = true;

            count = num;
            amount.text = "x" + count;
        } else
        {
            heldItem = null;
            itemImage.sprite = null;
            rarity.color = defaultRarity;
            itemImage.enabled = false;

            count = num;
            amount.text = "x" + count;
        }
    }
    public void PickUp()
    {
        FindAnyObjectByType<SFXPlayer>().PlayClip(click, Random.Range(0.8f, 1.2f));
        GameObject item = heldItem;
        mouse.heldItem = item;
        mouse.carrying = 2;
        button.enabled = false;
        itemImage.color = holding;
        StartCoroutine(HoverUntilDropped());
    }
    private IEnumerator HoverUntilDropped()
    {
        yield return new WaitUntil(() => mouse.carrying == 0);
        itemImage.color = normal;
        count--;
        amount.text = "x" + count;
        if (count == 0)
        {
            FindAnyObjectByType<SFXPlayer>().PlayClip(click, Random.Range(0.8f, 1.2f));
            heldItem = null;
            itemImage.sprite = null;
            itemImage.enabled = false;
            rarity.color = defaultRarity;
        } else
        {
            button.enabled = true;
        }
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        mouseOver = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        itemView.AddItemHolder(null);
        mouseOver = false;
    }
    private void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            if (!mouseOver)
            {
                
            } else 
            { 
                if (heldItem != null)
                {
                    itemView.AddItemHolder(this);
                }
            }
        }
    }
}
