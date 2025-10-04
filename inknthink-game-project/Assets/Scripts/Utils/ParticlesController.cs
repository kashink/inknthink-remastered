using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticlesController : MonoBehaviour
{
    [Header("Setup")]
    [SerializeField] List<ParticleSystem> particleList;
    [SerializeField] Vector2 interval;
    [SerializeField] float chance;

    float count = 0;
    float currentCount = 0;

    void Start()
    {
        UpdateCount();
    }

    void UpdateCount()
    {
        this.count = Random.Range(this.interval.x, this.interval.y);
    }

    void Update()
    {
        if (GameManager.Instance.gameState != GameState.GameRunning) return;

        this.currentCount += Time.deltaTime;
        if (this.currentCount >= this.count)
        {
            this.currentCount = 0;
            UpdateCount();

            if (Random.Range(0, 100) <= this.chance)
            {
                foreach (var particle in this.particleList)
                {
                    particle.Play();
                }
            }
        }
    }
}
