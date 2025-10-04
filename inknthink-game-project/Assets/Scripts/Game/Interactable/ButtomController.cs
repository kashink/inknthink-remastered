using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class ButtomController : MonoBehaviour
{
    [Header("SETUP")]
    [SerializeField] public JoystickIndex joystickIndex;
    [SerializeField] public Sprite pressedSprite;
    [SerializeField] public Sprite unpressedSprite;
    [SerializeField] public List<DoorController> unlockDoorList;
    [SerializeField] public List<MovingPlatformController> unlockPlatformList;
    [SerializeField] public List<int> indexList;

    [Header("EMPTY SETUP")]
    [SerializeField] public bool isEmpty = false;
    [SerializeField] public Sprite p1PressedSprite;
    [SerializeField] public Sprite p1UnpressedSprite;
    [SerializeField] public Sprite p2PressedSprite;
    [SerializeField] public Sprite p2UnpressedSprite;

    float triggerYOffset = 0.5f;
    bool buttonPressed = false;

    GameObject doorSound;

    private void Start()
    {
        this.GetComponent<SpriteRenderer>().sprite = unpressedSprite;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (this.isEmpty)
        {
            switch (collision.gameObject.tag)
            {
                case "P1":
                    SoundManager.Instance.PlayButtonPainted();
                    AchievementUtils.GetAchievent(Achievement.PAINT_EMPTY_INTERACTABLE);
                    this.joystickIndex = JoystickIndex.Joystick1;
                    this.pressedSprite = this.p1PressedSprite;
                    this.unpressedSprite = this.p1UnpressedSprite;
                    this.GetComponent<SpriteRenderer>().sprite = this.unpressedSprite;
                    FindDoorsForEmptyButtom(collision.gameObject.tag);
                    this.tag = $"{collision.gameObject.tag}Buttom";

                    this.isEmpty = false;
                    break;
                case "P2":
                    SoundManager.Instance.PlayButtonPainted();
                    AchievementUtils.GetAchievent(Achievement.PAINT_EMPTY_INTERACTABLE);
                    this.joystickIndex = JoystickIndex.Joystick2;
                    this.pressedSprite = this.p2PressedSprite;
                    this.unpressedSprite = this.p2UnpressedSprite;
                    this.GetComponent<SpriteRenderer>().sprite = this.unpressedSprite;
                    FindDoorsForEmptyButtom(collision.gameObject.tag);
                    this.tag = $"{collision.gameObject.tag}Buttom";

                    this.isEmpty = false;
                    break;
            }

            return;
        }

        string playerTag = PlayerTag();

        if (collision.gameObject.tag == playerTag && collision.gameObject.transform.position.y > (this.transform.position.y + this.triggerYOffset))
        {
            AchievementUtils.GetAchievent(Achievement.PRESS_BUTTOM);
            this.buttonPressed = true;
            SoundManager.Instance.PlayButtonPressed();
            this.GetComponent<SpriteRenderer>().sprite = pressedSprite;

            foreach(DoorController door in this.unlockDoorList)
            {
                door.Open();
            }

            if (this.unlockDoorList.Count > 0)
            {
                destroyDoorSound();
                this.doorSound = SoundManager.Instance.PlayDoorOpening();
            }

            foreach (MovingPlatformController platform in this.unlockPlatformList)
            {
                platform.Activate();
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (GameManager.Instance.destroyingScene || !this.buttonPressed) return;

        string playerTag = PlayerTag();

        if (collision.gameObject.tag == playerTag)
        {
            this.buttonPressed = false;
            SoundManager.Instance.PlayButtonUnpressed();
            this.GetComponent<SpriteRenderer>().sprite = unpressedSprite;

            foreach (DoorController door in this.unlockDoorList)
            {
                door.Close();
            }

            if (this.unlockDoorList.Count > 0)
            {
                destroyDoorSound();
                this.doorSound = SoundManager.Instance.PlayDoorClosing();
            }

            foreach (MovingPlatformController platform in this.unlockPlatformList)
            {
                platform.Deactivate();
            }
        }
    }

    void destroyDoorSound()
    {
        if (this.doorSound == null) return;

        Destroy(this.doorSound);
        this.doorSound = null;
    }

    private string PlayerTag()
    {
        return this.joystickIndex == JoystickIndex.Joystick1 ? "P1" : "P2";
    }

    private void FindDoorsForEmptyButtom(string tag)
    {
        List<DoorController> newList = new List<DoorController>();
        foreach (GameObject door in GameObject.FindGameObjectsWithTag($"{tag}Door"))
        {
            foreach(int doorIndex in door.GetComponent<DoorController>().indexList)
            {
                if (this.indexList.Contains(doorIndex))
                {
                    newList.Add(door.GetComponent<DoorController>());
                    break;
                }
            }
        }
        this.unlockDoorList = newList;
    }
}
