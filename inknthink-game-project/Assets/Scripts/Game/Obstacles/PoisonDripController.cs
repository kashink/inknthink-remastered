using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoisonDripController : MonoBehaviour
{
    [Header("SETUP")]
    [SerializeField] bool playSound = false;
    [SerializeField] public Vector2 colMaxOffset;
    [SerializeField] public Vector2 colMinOffset;
    [SerializeField] public Vector2 colMaxSize;
    [SerializeField] public Vector2 colMinSize;
    [SerializeField] public float minIntervalCol = 0.5f;
    [SerializeField] public float maxIntervalCol = 2f;
    [SerializeField] public float delayToDrip = 2.5f;
    private float currentDelayToDrip = 0f;
    private Animator anim;
    private BoxCollider2D col;

    private bool firstDrip = true;

    void Start()
    {
        this.col = this.GetComponent<BoxCollider2D>();
        this.anim = this.GetComponent<Animator>();   
    }

    void Update()
    {
        HandleDrip();
    }
    private void HandleDrip()
    {
        this.currentDelayToDrip += 1 * Time.deltaTime;

        if (this.currentDelayToDrip >= this.minIntervalCol && this.currentDelayToDrip <= this.maxIntervalCol && !this.firstDrip)
        {
            this.col.offset = this.colMaxOffset;
            this.col.size = this.colMaxSize;
        } else
        {
            this.col.offset = this.colMinOffset;
            this.col.size = this.colMinSize;
        }

        if (this.currentDelayToDrip >= this.delayToDrip)
        {
            this.firstDrip = false;
            this.currentDelayToDrip = 0;
            this.anim.SetTrigger(Animator.StringToHash("drip"));
            if (this.playSound) SoundManager.Instance.PlayPoisonDrip();
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag != "P1" && collision.gameObject.tag != "P2") return;

        collision.gameObject.GetComponent<PlayerController>().PlayerStuck();
    }
}
