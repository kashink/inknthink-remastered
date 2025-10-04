using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EndgameController : MonoBehaviour
{
    private bool p1Pressed = false;
    private bool p2Pressed = false;
    private Animator anim;

    private void Start()
    {
        this.anim = GetComponent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (GameManager.Instance.gameState != GameState.GameRunning) return;

        if (collision.gameObject.tag == "P1")
        {
            this.p1Pressed = true;
        }
        if (collision.gameObject.tag == "P2")
        {
            this.p2Pressed = true;
        }

        DecideSprite();
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (GameManager.Instance.gameState != GameState.GameRunning) return;

        if (collision.gameObject.tag == "P1")
        {
            SoundManager.Instance.PlayFlagOut();
            this.p1Pressed = false;
        }
        if (collision.gameObject.tag == "P2")
        {
            SoundManager.Instance.PlayFlagOut();
            this.p2Pressed = false;
        }

        DecideSprite();
    }

    private void DecideSprite()
    {
        this.anim.SetBool("P1Active", this.p1Pressed);
        this.anim.SetBool("P2Active", this.p2Pressed);

        if (this.p1Pressed && this.p2Pressed)
        {
            SoundManager.Instance.PlayFlagIn2();
            GameManager.Instance.ChangeState(GameState.Victory);
        } else if (this.p1Pressed || this.p2Pressed)
        {
            SoundManager.Instance.PlayFlagIn1();
        }
    }
}
