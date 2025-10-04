using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class RatController : MonoBehaviour
{
    [Header("SETUP")]
    [SerializeField] float minSpeed = 8;
    [SerializeField] float maxSpeed = 15;
    [SerializeField] float maxDestX;
    [SerializeField] float minDestX;
    [SerializeField] int maxPoints = 4;
    [SerializeField] int minPoints = 1;

    [Header("CHANCE TO MOVE")]
    [SerializeField] float moveChance = 5;
    [SerializeField] float moveCheckInterval = 1;
    float currentMoveCheckInterval = 0;

    float initialXPos;
    List<float> destList = new List<float>();
    int currentIndex = 0;
    bool isMoving = false;
    float speed = 0;

    void Start()
    {
        this.initialXPos = this.gameObject.transform.position.x;
    }

    void Update()
    {
        if (GameManager.Instance.gameState != GameState.GameRunning) return;

        if (!this.isMoving)
        {
            this.currentMoveCheckInterval += Time.deltaTime;
            if (this.currentMoveCheckInterval < this.moveCheckInterval) return;
            this.currentMoveCheckInterval = 0;

            if (this.moveChance >= Random.Range(0, 100)) StartMoving();

            return;
        }

        Vector3 destPos = this.gameObject.transform.position;
        destPos.x = this.destList[this.currentIndex];

        this.gameObject.transform.position = Vector3.MoveTowards(this.gameObject.transform.position, destPos, this.speed * Time.deltaTime);

        if (Vector3.Distance(this.gameObject.transform.position, destPos) < 0.001f) NextPoint();
    }

    void ChangeDirection()
    {
        Vector3 scale = this.gameObject.transform.localScale;
        scale.x = this.gameObject.transform.position.x > this.destList[this.currentIndex] ? 1 : -1;
        this.gameObject.transform.localScale = scale;
    }

    void StartMoving()
    {
        this.currentIndex = 0;
        this.destList = new List<float> { initialXPos };

        for (int i = 0; i < Random.Range(this.minPoints, this.maxPoints * 2); i++)
        {
            if (i > 0)
            {
                if (this.destList[i] > this.destList[i - 1])
                {
                    this.destList.Add(Random.Range(this.minDestX, this.destList[i]));
                } else
                {
                    this.destList.Add(Random.Range(this.destList[i], this.maxDestX));
                }
            } else
            {
                this.destList.Add(Random.Range(this.minDestX, this.maxDestX));
            }
        }

        this.destList.Add(initialXPos);
        ChangeDirection();
        this.speed = Random.Range(this.minSpeed, this.maxSpeed);

        this.isMoving = true;
    }

    void NextPoint()
    {
        this.currentIndex++;
        if (this.currentIndex >= this.destList.Count)
        {
            this.isMoving = false;
            return;
        }

        this.speed = this.currentIndex == (this.destList.IndexOf(this.destList.Last())) ? this.maxSpeed : Random.Range(this.minSpeed, this.maxSpeed);
        ChangeDirection();
    }
}
