using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpiderController : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] float animationCheckInterval;
    [SerializeField] float animationChance;

    float currentAnimationCheckInterval = 0f;

    private void Update()
    {
        if (GameManager.Instance.gameState != GameState.GameRunning) return;

        this.currentAnimationCheckInterval += Time.deltaTime;
        if (this.currentAnimationCheckInterval >= this.animationCheckInterval)
        {
            this.currentAnimationCheckInterval = 0;

            float random = Random.Range(0, 100);
            if (random <= this.animationChance)
            {
                GetComponent<Animator>().SetTrigger("Move");
            }
        }
    }
}
