using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatformCollisionController : MonoBehaviour
{
    [Header("SETUP")] [SerializeField] private bool crackedTile = false;
    [SerializeField] private List<Sprite> crackedSprites;
    [SerializeField] private float delayToCrack = 1f;
    [SerializeField] private float delayToRestore = 5f;
    [SerializeField] private float delayToUncrack = 0.2f;
    private bool cracking = false;
    private bool cracked = false;
    private bool restore = false;
    private int currentIndex = 0;
    private float currentDelayToCrack = 0;

    private GameObject leftSplash;
    private GameObject rightSplash;
    private GameObject TopSplash;
    private GameObject DownSplash;

    private JoystickIndex leftSplashOwner;
    private JoystickIndex rightSplashOwner;
    private JoystickIndex TopSplashOwner;
    private JoystickIndex DownSplashOwner;

    void Update()
    {
        if (GameManager.Instance.gameState != GameState.GameRunning || !cracking) return;

        this.currentDelayToCrack += Time.deltaTime;

        if (this.restore)
        {
            if (this.currentDelayToCrack >= this.delayToUncrack)
            {
                this.currentDelayToCrack = 0;

                this.currentIndex--;

                this.GetComponent<SpriteRenderer>().enabled = true;
                this.GetComponent<BoxCollider2D>().enabled = true;

                if (this.currentIndex == 0)
                {
                    this.GetComponent<SpriteRenderer>().sprite = this.crackedSprites[this.currentIndex];
                    this.cracked = false;
                    this.cracking = false;
                    this.restore = false;
                }
                else
                {
                    this.GetComponent<SpriteRenderer>().sprite = this.crackedSprites[this.currentIndex];
                }
            }

            return;
        }

        if (this.cracked)
        {
            if (this.currentDelayToCrack >= this.delayToRestore)
            {
                SoundManager.Instance.PlayTileRestoring();
                this.currentDelayToCrack = 0;
                this.restore = true;
            }
            
            return;
        }

        if (this.currentDelayToCrack >= this.delayToCrack)
        {
            this.currentDelayToCrack = 0;
            this.currentIndex++;

            if (this.currentIndex >= this.crackedSprites.Count)
            {
                this.GetComponent<SpriteRenderer>().enabled = false;
                this.GetComponent<BoxCollider2D>().enabled = false;
                this.cracked = true;
            } else
            {
                this.GetComponent<SpriteRenderer>().sprite = this.crackedSprites[this.currentIndex];
            }
        }
    }

    public void PlayerCollision(JoystickIndex joystickIndex, GameObject splash, Direction direction)
    {
        if (this.crackedTile)
        {
            if (this.cracking) return;
                
            SoundManager.Instance.PlayTileCracking();
            this.cracking = true;
            return;
        }

        bool stoled = false;
        bool scored = false;
        switch (direction)
        {
            case Direction.Left:
                if (this.leftSplash == null || this.leftSplashOwner != joystickIndex)
                {
                    scored = true;
                    this.leftSplashOwner = joystickIndex;
                    if (this.leftSplash != null)
                    {
                        stoled = true;
                        Destroy(this.leftSplash);
                    }
                    this.leftSplash = Instantiate(splash, this.transform);
                }
                break;
            case Direction.Right:
                if (this.rightSplash == null || this.rightSplashOwner != joystickIndex)
                {
                    scored = true;
                    this.rightSplashOwner = joystickIndex;
                    if (this.rightSplash != null)
                    {
                        stoled = true;
                        Destroy(this.rightSplash);
                    }
                    this.rightSplash = Instantiate(splash, this.transform);
                }
                break;
            case Direction.Top:
                if (this.TopSplash == null || this.TopSplashOwner != joystickIndex)
                {
                    scored = true;
                    this.TopSplashOwner = joystickIndex;
                    if (this.TopSplash != null)
                    {
                        stoled = true;
                        Destroy(this.TopSplash);
                    }
                    this.TopSplash = Instantiate(splash, this.transform);
                }
                break;
            case Direction.Down:
                if (this.DownSplash == null || this.DownSplashOwner != joystickIndex)
                {
                    scored = true;
                    this.DownSplashOwner = joystickIndex;
                    if (this.DownSplash != null)
                    {
                        stoled = true;
                        Destroy(this.DownSplash);
                    }
                    this.DownSplash = Instantiate(splash, this.transform);
                }
                break;
        }

        if (scored)
        {
            if (joystickIndex == JoystickIndex.Joystick1)
            {
                ScoreManager.Instance.P1Scored(stoled);
            }
            if (joystickIndex == JoystickIndex.Joystick2)
            {
                ScoreManager.Instance.P2Scored(stoled);
            }
        }
    }
}
