using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [Header("CONFIG")] [SerializeField] private PlayerScoreController p1ScoreController;
    [SerializeField] private PlayerScoreController p2ScoreController;
    [SerializeField] private float intervalBetweenScore = 0.2f;

    public static ScoreManager Instance;

    private int p1Score = 0;
    private int p2Score = 0;

    private int currentP1Score = 0;
    private int currentP2Score = 0;

    public bool countComplete = false;
    public bool resumeCount = false;

    private void Awake()
    {
        Instance = this;
    }

    public void P1Scored(bool stoled)
    {
        if (stoled) this.p2Score--;

        this.p1Score++;
    }

    public void P2Scored(bool stoled)
    {
        if (stoled) this.p1Score--;

        this.p2Score++;
    }

    public void StartCounting()
    {
        if (this.p1Score == this.p2Score)
        {
            AchievementUtils.GetAchievent(Achievement.PAINT_TIE);
        } else if (this.p1Score > this.p2Score)
        {
            AchievementUtils.GetAchievent(Achievement.PAINT_GREEN);
        } else
        {
            AchievementUtils.GetAchievent(Achievement.PAINT_PINK);
        }

        if (this.p1Score >= 100 || this.p2Score >= 100) AchievementUtils.GetAchievent(Achievement.SCORE_100);
        if ((this.p1Score + this.p2Score) >= 200) AchievementUtils.GetAchievent(Achievement.SCORE_200);

        StartCoroutine(CountScore());
    }

    IEnumerator CountScore()
    {
        yield return new WaitForSeconds(intervalBetweenScore);

        int maxScore = this.p1Score > this.p2Score ? this.p1Score : this.p2Score;

        if (!this.resumeCount)
        {
            bool playP1Sound = false;
            if (this.p1Score > this.currentP1Score)
            {
                playP1Sound = true;
                this.currentP1Score++;
                this.p1ScoreController.SetFillScore(maxScore, this.currentP1Score);
            }

            if (this.p2Score > this.currentP2Score)
            {
                this.currentP2Score++;
                this.p2ScoreController.SetFillScore(maxScore, this.currentP2Score);
            }

            if (playP1Sound)
            {
                SoundManager.Instance.PlayScoreP1();
            } else
            {
                SoundManager.Instance.PlayScoreP2();
            }
        } else
        {
            this.currentP1Score = this.p1Score;
            this.p1ScoreController.SetFillScore(maxScore, this.currentP1Score);

            this.currentP2Score = this.p2Score;
            this.p2ScoreController.SetFillScore(maxScore, this.currentP2Score);
        }

        if (this.currentP1Score < maxScore && this.currentP2Score < maxScore)
        {
            StartCoroutine(CountScore());
        } else
        {
            StartCoroutine(SetPlace());
        }
    }

    IEnumerator SetPlace()
    {
        yield return new WaitForSeconds(intervalBetweenScore);

        SoundManager.Instance.PlayScoreDone();

        if (this.p1Score == this.p2Score)
        {
            this.p1ScoreController.SetPosition("Tie");
            this.p2ScoreController.SetPosition("Tie");
        } else if (this.p1Score > this.p2Score)
        {
            this.p1ScoreController.SetPosition("1st");
            this.p2ScoreController.SetPosition("2nd");
        }
        else
        {
            this.p1ScoreController.SetPosition("2nd");
            this.p2ScoreController.SetPosition("1st");
        }
        this.countComplete = true;
    }
}
