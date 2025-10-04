using FMOD;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingPlatformController : MonoBehaviour
{
    [Header("SETUP")]
    [SerializeField] public JoystickIndex joystickIndex;
    [SerializeField] public float movementSpeed;
    [SerializeField] public Vector3 targetPosition;
    [SerializeField] public List<int> indexList;

    [Header("EMPTY SETUP")]
    [SerializeField] public Sprite p1Platform;
    [SerializeField] public Sprite p2Platform;
    [SerializeField] public int p1PlatformLayerIndex;
    [SerializeField] public int p2PlatformLayerIndex;

    [Header("SOUND")]
    [SerializeField] float distanceToFinalSound = 4;
    [SerializeField] FMODUnity.EventReference fmodEvent;
    private FMOD.Studio.EventInstance movingSound;
    bool playedFinalSound = false;

    public GameObject playerAttached;
    public bool isActivated = false;

    private Vector3 initialPosition;

    void Start()
    {
        this.movingSound = FMODUnity.RuntimeManager.CreateInstance(fmodEvent);
        this.initialPosition = this.gameObject.transform.position;
    }

    void Update()
    {
        if (this.isActivated)
        {
            if (Vector3.Distance(this.gameObject.transform.position, this.targetPosition) < 0.001f) return;

            float step = this.movementSpeed * Time.deltaTime;
            this.gameObject.transform.position = Vector3.MoveTowards(this.gameObject.transform.position, this.targetPosition, step);

            if (Vector3.Distance(this.gameObject.transform.position, this.targetPosition) < this.distanceToFinalSound && !this.playedFinalSound)
            {
                this.playedFinalSound = true;
                this.movingSound.setParameterByName("elevador_final", 1);
            }

            if (this.playerAttached != null)
            {
                PlayerController playerController = this.playerAttached.GetComponent<PlayerController>();
                float moveX = 0;
                float moveY = 0;
                if (this.gameObject.transform.position.x > this.targetPosition.x)
                {
                    if (playerController._colLeft) return;
                    moveX = -1;
                } else if (this.gameObject.transform.position.x < this.targetPosition.x)
                {
                    if (playerController._colRight) return;
                    moveX = 1;
                } else if (this.gameObject.transform.position.y > this.targetPosition.y)
                {
                    moveY = -1;
                }
                else if (this.gameObject.transform.position.y < this.targetPosition.y)
                {
                    if (playerController._colUp)
                    {
                        DettachPlayer();
                        playerController.PlayerStuck();
                        return;
                    }
                    moveY = 1;
                }

                if (moveY < 0 && playerController._colDown && playerController._colLeft && playerController._colRight && !playerController._colUp)
                {
                    return;
                }

                this.playerAttached.transform.position = 
                    Vector3.MoveTowards(
                        this.playerAttached.transform.position, 
                        new Vector3(this.playerAttached.transform.position.x + (moveX * 10), this.playerAttached.transform.position.y + (moveY * 10), this.playerAttached.transform.position.z), 
                        step);
            }
        }
        else
        {
            if (Vector3.Distance(this.gameObject.transform.position, this.initialPosition) < 0.001f) return;

            float step = this.movementSpeed * Time.deltaTime;
            this.gameObject.transform.position = Vector3.MoveTowards(this.gameObject.transform.position, this.initialPosition, step);

            if (Vector3.Distance(this.gameObject.transform.position, this.initialPosition) < this.distanceToFinalSound && !this.playedFinalSound)
            {
                this.playedFinalSound = true;
                this.movingSound.setParameterByName("elevador_final", 1);
            }

            if (this.playerAttached != null)
            {
                PlayerController playerController = this.playerAttached.GetComponent<PlayerController>();
                float moveX = 0;
                float moveY = 0;
                if (this.gameObject.transform.position.x > this.initialPosition.x)
                {
                    moveX = -1;
                }
                else if (this.gameObject.transform.position.x < this.initialPosition.x)
                {
                    moveX = 1;
                }
                else if (this.gameObject.transform.position.y > this.initialPosition.y)
                {
                    moveY = -1;
                }
                else if (this.gameObject.transform.position.y < this.initialPosition.y)
                {
                    if (playerController._colUp)
                    {
                        DettachPlayer();
                        playerController.PlayerStuck();
                        return;
                    }
                    moveY = 1;
                }

                if (moveY < 0 && playerController._colDown && playerController._colLeft && playerController._colRight && !playerController._colUp)
                {
                    return;
                }

                this.playerAttached.transform.position =
                    Vector3.MoveTowards(
                        this.playerAttached.transform.position,
                        new Vector3(this.playerAttached.transform.position.x + (moveX * 10), this.playerAttached.transform.position.y + (moveY * 10), this.playerAttached.transform.position.z),
                        step);
            }
        }
    }

    public bool IsMoving()
    {
        return (this.isActivated && Vector3.Distance(this.gameObject.transform.position, this.targetPosition) >= 0.001f)
            || (!this.isActivated && Vector3.Distance(this.gameObject.transform.position, this.initialPosition) >= 0.001f);
    }

    public void Activate()
    {
        this.playedFinalSound = false;
        this.movingSound.setParameterByName("elevador_ative", 0);
        this.movingSound.setParameterByName("elevador_final", 0);
        this.movingSound.start();

        this.isActivated = true;
    }

    public void Deactivate()
    {
        this.playedFinalSound = false;
        this.movingSound.setParameterByName("elevador_ative", 1);
        this.movingSound.setParameterByName("elevador_final", 0);
        this.movingSound.start();

        this.isActivated = false;
    }

    public void AttachPlayer(GameObject player)
    {
        this.playerAttached = player;
    }

    public void DettachPlayer()
    {
        this.playerAttached = null;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (this.tag == "EmptyDoor" && this.gameObject.layer == 10)
        {
            switch (collision.gameObject.tag)
            {
                case "P1":
                    SoundManager.Instance.PlayDoorPainted();
                    this.gameObject.layer = this.p1PlatformLayerIndex;
                    this.GetComponent<SpriteRenderer>().sprite = this.p1Platform;
                    this.tag = $"{collision.gameObject.tag}MovingPlatform";
                    FindButtomsForEmptyPlatform(collision.gameObject.tag);
                    break;
                case "P2":
                    SoundManager.Instance.PlayDoorPainted();
                    this.gameObject.layer = this.p2PlatformLayerIndex;
                    this.GetComponent<SpriteRenderer>().sprite = this.p2Platform;
                    this.tag = $"{collision.gameObject.tag}MovingPlatform";
                    FindButtomsForEmptyPlatform(collision.gameObject.tag);

                    break;
            }

            return;
        }
    }

    private void FindButtomsForEmptyPlatform(string tag)
    {
        foreach (GameObject buttom in GameObject.FindGameObjectsWithTag($"{tag}Buttom"))
        {
            foreach (int buttomIndex in buttom.GetComponent<ButtomController>().indexList)
            {
                if (this.indexList.Contains(buttomIndex))
                {
                    buttom.GetComponent<ButtomController>().unlockPlatformList.Add(this);
                    break;
                }
            }
        }
    }
}
