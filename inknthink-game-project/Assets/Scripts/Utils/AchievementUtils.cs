using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Steamworks;

public enum Achievement { 
    PRESS_BUTTOM, 
    PAINT_EMPTY_INTERACTABLE, 
    GOLDEN_KEY, 
    LILAC_KEY, 
    RED_KEY, 
    COMPLETE_ALL_LEVELS, 
    USE_ALL_KEYS, 
    COMPLETE_GAME, 
    PAINT_GREEN, 
    PAINT_PINK, 
    PAINT_TIE, 
    SCORE_100, 
    SCORE_200, 
    CHANGE_CHARACTER_SELECTION, 
    GIRL_POWER,
    SPOOKED
}
public static class AchievementUtils
{
    public static void GetAchievent(Achievement achievement)
    {
        if (SteamManager.Initialized)
        {
            bool tutorialCompleted;
            SteamUserStats.GetAchievement(achievement.ToString(), out tutorialCompleted);
        
            if (tutorialCompleted == false)
            {
                SteamUserStats.SetAchievement(achievement.ToString());
                SteamUserStats.StoreStats();
            }
        }
    }
}
