using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class LightController : MonoBehaviour
{
    [Header("SETUP")] [SerializeField] private bool blink = false;
    [SerializeField] private Vector2 delayBetweenBlink = new Vector2(1, 3);
    [SerializeField] private float blinkChance = 20f;
    [SerializeField] private float blinkSpeed = 1f;
    [SerializeField] private float blinkMaxIntensity = 1f;
    [SerializeField] private float blinkMinIntensity = 0;
    [SerializeField] private float blinkQuantity = 2;

    private bool blinking = false;
    private float defaultIntensity = 0.8f;
    private float betweenBlinkCount = 0;
    private float currentDelayBetweenBlink = 0;
    private int currentBlinkTime = 0;
    private bool fading = true;

    void Start()
    {
        this.defaultIntensity = this.GetComponent<UnityEngine.Rendering.Universal.Light2D>().intensity;
        UpdateBetweenBlinkCount();
    }

    void UpdateBetweenBlinkCount()
    {
        this.betweenBlinkCount = Random.Range(this.delayBetweenBlink.x, this.delayBetweenBlink.y);
    }

    void Update()
    {
        if (GameManager.Instance.gameState != GameState.GameRunning) return;

        if (this.blinking)
        {
            if (this.fading)
            {
                float intensity = this.GetComponent<UnityEngine.Rendering.Universal.Light2D>().intensity;
                intensity -= Time.deltaTime * this.blinkSpeed;
                if (intensity <= this.blinkMinIntensity) intensity = this.blinkMinIntensity;

                this.GetComponent<UnityEngine.Rendering.Universal.Light2D>().intensity = intensity;

                if (this.GetComponent<UnityEngine.Rendering.Universal.Light2D>().intensity <= this.blinkMinIntensity) this.fading = false;
            } else
            {
                float intensity = this.GetComponent<UnityEngine.Rendering.Universal.Light2D>().intensity;
                intensity += Time.deltaTime * this.blinkSpeed;
                if (intensity >= this.blinkMinIntensity) intensity = this.blinkMaxIntensity;

                this.GetComponent<UnityEngine.Rendering.Universal.Light2D>().intensity = intensity;

                if (this.GetComponent<UnityEngine.Rendering.Universal.Light2D>().intensity >= this.blinkMaxIntensity)
                {
                    this.fading = true;

                    this.currentBlinkTime++;
                    if (this.currentBlinkTime >= this.blinkQuantity)
                    {
                        this.currentBlinkTime = 0;
                        this.GetComponent<UnityEngine.Rendering.Universal.Light2D>().intensity = this.defaultIntensity;
                        this.blinking = false;
                    }
                }
            }
        } else
        {
            this.currentDelayBetweenBlink += Time.deltaTime;
            if (this.currentDelayBetweenBlink >= this.betweenBlinkCount)
            {
                UpdateBetweenBlinkCount();
                this.currentDelayBetweenBlink = 0;

                float random = Random.Range(0, 100);
                if (random <= this.blinkChance)
                {
                    this.blinking = true;
                    SoundManager.Instance.PlayLightBlink();
                }
            }
        }
    }
}
