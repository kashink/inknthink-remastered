using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GhostController : MonoBehaviour
{
    [Header("SETUP")]
    [SerializeField] List<Sprite> animationSprites;
    [SerializeField] List<Sprite> booAnimationSprites;
    [SerializeField] List<Sprite> scareAnimationSprites;
    [SerializeField] float animationCD = 0.3f;
    int animationSpriteIndex = 0;
    float currentAnimationCD = 0;

    List<Sprite> currentAnimationSprites;

    [SerializeField] Vector2 initialPosition;
    [SerializeField] Vector2 finalPosition;
    [SerializeField] float movementSpeed = 0.05f;
    bool goingRight = true;

    [SerializeField] float fadeChance = 20;
    [SerializeField] float fadeSpeed = 0.5f;
    bool fading = false;
    bool scaring = false;

    private void Start()
    {
        Color color = this.GetComponent<SpriteRenderer>().color;
        color.a = 0;
        this.GetComponent<SpriteRenderer>().color = color;

        this.currentAnimationSprites = this.animationSprites;
    }

    void Update()
    {
        if (GameManager.Instance.gameState != GameState.GameRunning) return;

        if (this.fading)
        {
            Color color = this.GetComponent<SpriteRenderer>().color;
            color.a += Time.deltaTime * this.fadeSpeed;
            this.GetComponent<SpriteRenderer>().color = color;

            if (color.a >= 1) this.fading = false;
        } else
        {
            Color color = this.GetComponent<SpriteRenderer>().color;
            if (color.a > 0)
            {
                color.a -= Time.deltaTime * this.fadeSpeed;
                this.GetComponent<SpriteRenderer>().color = color;
            }
        }

        this.currentAnimationCD += Time.deltaTime;
        if (this.currentAnimationCD >= this.animationCD)
        {
            this.currentAnimationCD = 0;
            this.animationSpriteIndex++;
            if (this.animationSpriteIndex >= this.currentAnimationSprites.Count) this.animationSpriteIndex = 0;

            this.GetComponent<SpriteRenderer>().sprite = this.currentAnimationSprites[this.animationSpriteIndex];
        }

        if (this.goingRight)
        {
            this.gameObject.transform.position = Vector3.MoveTowards(this.gameObject.transform.position, this.finalPosition, this.movementSpeed * Time.deltaTime);

            if (this.gameObject.transform.position.x >= this.finalPosition.x)
            {
                this.gameObject.transform.localScale = new Vector3(-1, 1, 1);
                this.goingRight = false;
                FadeChance();
            }
        } else
        {
            this.gameObject.transform.position = Vector3.MoveTowards(this.gameObject.transform.position, this.initialPosition, this.movementSpeed * Time.deltaTime);

            if (this.gameObject.transform.position.x <= this.initialPosition.x)
            {
                this.gameObject.transform.localScale = new Vector3(1, 1, 1);
                this.goingRight = true;
                FadeChance();
            }
        }
    }

    void FadeChance()
    {
        this.currentAnimationSprites = this.animationSprites;
        this.scaring = false;
        float random = Random.Range(0, 100);
        if (random <= this.fadeChance)
        {
            this.fading = true;
            SoundManager.Instance.PlayGhost();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if ((collision.gameObject.tag == "P1" || collision.gameObject.tag == "P2") && !this.scaring)
        {
            this.scaring = true;

            float random = Random.Range(0, 100);
            if (random <= 50)
            {
                this.currentAnimationSprites = this.booAnimationSprites;
            } else
            {
                this.currentAnimationSprites = this.scareAnimationSprites;
            }
        }
    }
}
