using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Moveable : MonoBehaviour
{
    public bool placed = true;
    public bool active;
    private GameObject mouse;
    private Mouse mouseComp;
    public Outline outline;
    [SerializeField] private Color pickUp, dropItem;
    private TeamManager teamManager;
    private void Start()
    {
        teamManager = FindAnyObjectByType<TeamManager>();
        pickUp = new Color(0, 1f, 0, 1f);
        dropItem = new Color(1f, 0.7f, 0, 1f);
        mouse = GameObject.Find("Mouse");
        mouseComp = mouse.GetComponent<Mouse>();
        outline.enabled = false;
    }
    private void OnMouseEnter()
    {
        if (active)
        {
            outline.enabled = true;
            if (mouseComp.carrying == 2)
            {
                outline.OutlineColor = dropItem;
            } else
            {
                outline.OutlineColor = pickUp;
            }
        }
    }
    private void OnMouseExit()
    {
        if (active)
        {
            outline.enabled = false;
        }
    }
    private void OnMouseOver()
    {
        if (active)
        {
            if (Input.GetMouseButtonDown(0))
            {
                if (placed && mouseComp.carrying == 0) //pick up if placed
                {
                    mouseComp.lastHolder = transform.parent.GetComponent<Holder>();
                    transform.parent.GetComponent<Holder>().actor = null;

                    placed = false;
                    GetComponent<Unit>().enabled = false;
                    GetComponent<BoxCollider>().enabled = false;
                    transform.parent = mouse.transform;
                    mouseComp.carrying = 1;
                    mouseComp.heldActor = gameObject;
                    transform.localPosition = Vector3.up;
                    outline.enabled = true;
                }
                if (placed && mouseComp.carrying == 2) //add item to unit
                {
                    GetComponent<ItemController>().AddItem(mouseComp.heldItem);
                    teamManager.AddMemberItem(mouseComp.heldItem, transform.GetComponentInParent<Holder>());
                    foreach (ItemEffects effect in mouseComp.heldItem.GetComponent<Item>().passiveEffects)
                    {
                        effect.TriggerEffect(GetComponent<Unit>(), transform.parent.GetComponent<Holder>());
                    }
                    mouseComp.heldItem = null;
                }
            }
        }
    }
}
