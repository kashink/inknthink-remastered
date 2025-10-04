using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerScoreController : MonoBehaviour
{
    [Header("CONFIG")] [SerializeField] private GameObject scoreBg;
    [SerializeField] private GameObject scoreFill;
    [SerializeField] private GameObject scoreText;
    [SerializeField] private GameObject playerSprite;
    [SerializeField] private GameObject positionShadow;
    [SerializeField] private GameObject positionText;
    [SerializeField] private JoystickIndex joystickIndex;

    void Start()
    {
        this.positionShadow.SetActive(false);
        this.positionText.SetActive(false);

        SetFillScore(0, 0);

        switch (this.joystickIndex)
        {
            case JoystickIndex.Joystick1:
                this.playerSprite.GetComponent<Image>().sprite = SavedData.player1Sprite;
                break;
            case JoystickIndex.Joystick2:
                this.playerSprite.GetComponent<Image>().sprite = SavedData.player2Sprite;
                break;
        }
    }

    public void SetFillScore(int maxScore, int currentScore)
    {
        this.scoreText.GetComponent<Text>().text = $"{currentScore}";

        if (maxScore == 0 || currentScore == 0)
        {
            this.scoreFill.GetComponent<RectTransform>().sizeDelta = new Vector2(this.scoreFill.GetComponent<RectTransform>().sizeDelta.x, 0);
            return;
        }

        float percentage = (float)currentScore / (float)maxScore;
        Vector2 totalSize = this.scoreBg.GetComponent<RectTransform>().sizeDelta;
        this.scoreFill.GetComponent<RectTransform>().sizeDelta = new Vector2(this.scoreFill.GetComponent<RectTransform>().sizeDelta.x, totalSize.y * percentage);

        float yPos = 380 - (380 - (380 * percentage));
        this.scoreText.GetComponent<RectTransform>().localPosition = new Vector3(0, yPos, 0);
    }

    public void SetPosition(string position)
    {
        this.positionShadow.SetActive(true);
        this.positionText.SetActive(true);

        this.positionShadow.GetComponent<Text>().text = position;
        this.positionText.GetComponent<Text>().text = position;
    }
}
