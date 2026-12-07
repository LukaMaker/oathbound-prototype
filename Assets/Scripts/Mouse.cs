using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mouse : MonoBehaviour
{
    public int carrying = 0; //0-empty, 1-unit, 2-item
    public Holder curHolder, lastHolder;
    public GameObject heldActor, heldItem;
    public TeamManager teamManager;
    [SerializeField] private BackpackController backpack;
    [SerializeField] private UnitView unitView;
    [SerializeField] private ItemView itemView;
    public Unit selectedUnit;
    [SerializeField] private AudioClip click;
    void Update()
    {
        RaycastHit hit;
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out hit))
        {
            if (hit.collider != null)
            {
                transform.position = hit.point;
            }
        }

        if (Input.GetMouseButtonUp(0))
        {
            if (carrying == 1)
            {
                FindAnyObjectByType<SFXPlayer>().PlayClip(click, Random.Range(0.8f, 1.2f));
                PlaceUnit();
            }
        }
        if (Input.GetMouseButtonDown(0))
        {
            if (carrying == 2)
            {
                //either drop item back in backpack or put on unit
                carrying = 0;
                if (heldItem != null) //will be set to null from Moveable in the unit if successfully placed
                {
                    backpack.DropInItem(heldItem);
                }
            }
        }
        if (Input.GetMouseButtonDown(1))
        {
            if (unitView.selected)
            {
                unitView.DeselectUnit();
            }
            if (selectedUnit != null)
            {
                unitView.SelectUnit(selectedUnit);
            }
        }
    }
    public void PlaceUnit()
    {
        if (curHolder != null)
        {
            teamManager.MoveMember((lastHolder.x, lastHolder.z), (curHolder.x, curHolder.z));

            carrying = 0;
            heldActor.transform.parent = curHolder.transform;
            curHolder.actor = heldActor;
            heldActor.transform.localPosition = Vector3.up * 0.5f;

            heldActor.GetComponent<Unit>().enabled = true; //might need to change this and only enable when game starts
            heldActor.GetComponent<BoxCollider>().enabled = true;
            heldActor.GetComponent<Moveable>().placed = true;
        } else
        {
            carrying = 0;
            heldActor.transform.parent = lastHolder.transform;
            lastHolder.actor = heldActor;
            heldActor.transform.localPosition = Vector3.up * 0.5f;

            heldActor.GetComponent<Unit>().enabled = true; //might need to change this and only enable when game starts
            heldActor.GetComponent<BoxCollider>().enabled = true;
            heldActor.GetComponent<Moveable>().placed = true;
        }
    }
}
