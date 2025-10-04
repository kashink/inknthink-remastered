using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CompleteGameController : MonoBehaviour
{
    [Header("SETUP")]
    [SerializeField] public bool halloween = false;

    void Start()
    {
        if (this.halloween)
        {
            AchievementUtils.GetAchievent(Achievement.SPOOKED);
        } else
        {
            AchievementUtils.GetAchievent(Achievement.COMPLETE_GAME);
        }
    }
}
