using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorController : MonoBehaviour
{
    [Header("SETUP")]
    [SerializeField] public float openSpeed;
    [SerializeField] public float currentYScale = 1f;
    [SerializeField] public List<int> indexList;

    [Header("EMPTY SETUP")]
    [SerializeField] public SpriteRenderer doorSpriteRenderer;
    [SerializeField] public Sprite p1Door;
    [SerializeField] public Sprite p2Door;
    [SerializeField] public int p1DoorLayerIndex;
    [SerializeField] public int p2DoorLayerIndex;

    public bool isOpen = false;

    void Update()
    {
        Vector3 currentScale = this.gameObject.transform.localScale;

        if (this.isOpen)
        {
            if (this.gameObject.transform.localScale.y > 0)
            {
                float newY = currentScale.y - (this.openSpeed * Time.deltaTime);
                if (newY < 0) newY = 0;
                this.gameObject.transform.localScale = new Vector3(currentScale.x, newY, currentScale.z);
            }
        } else
        {
            if (this.gameObject.transform.localScale.y < this.currentYScale)
            {
                float newY = currentScale.y + (this.openSpeed * Time.deltaTime);
                if (newY > this.currentYScale) newY = this.currentYScale;
                this.gameObject.transform.localScale = new Vector3(currentScale.x, newY, currentScale.z);
            }
        }
    }

    public void Open()
    {
        this.isOpen = true;
    }

    public void Close()
    {
        this.isOpen = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (this.tag == "EmptyDoor" && this.gameObject.layer == 10)
        {
            switch (collision.gameObject.tag)
            {
                case "P1":
                    SoundManager.Instance.PlayDoorPainted();
                    this.gameObject.layer = this.p1DoorLayerIndex;
                    this.doorSpriteRenderer.sprite = this.p1Door;
                    this.tag = $"{collision.gameObject.tag}Door";
                    FindButtomsForEmptyDoor(collision.gameObject.tag);
                    break;
                case "P2":
                    SoundManager.Instance.PlayDoorPainted();
                    this.gameObject.layer = this.p2DoorLayerIndex;
                    this.doorSpriteRenderer.sprite = this.p2Door;
                    this.tag = $"{collision.gameObject.tag}Door";
                    FindButtomsForEmptyDoor(collision.gameObject.tag);

                    break;
            }

            return;
        }
    }

    private void FindButtomsForEmptyDoor(string tag)
    {
        foreach (GameObject buttom in GameObject.FindGameObjectsWithTag($"{tag}Buttom"))
        {
            foreach (int buttomIndex in buttom.GetComponent<ButtomController>().indexList)
            {
                if (this.indexList.Contains(buttomIndex))
                {
                    buttom.GetComponent<ButtomController>().unlockDoorList.Add(this);
                    break;
                }
            }
        }
    }
}
