using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class SavedData
{
    public static string currentLevel = "";
    public static string currentLevelHalloween = "";
    public static SelectModeOption gameMode = SelectModeOption.Normal;

    public static bool p1Female = false;
    public static bool p2Female = true;

    public static Sprite player1Sprite;
    public static Sprite player2Sprite;

    public static InputType? player1InputType = InputType.Keyboard; // null;
    public static InputType? player2InputType = null;

    public static JoystickIndex joystickIndexSinglePlayer;

    public static List<CollectableKeys> collectedKeys = new List<CollectableKeys>(); //TESTAR PORTA  {CollectableKeys.GoldenKey, CollectableKeys.RedKey, CollectableKeys.LilacKey};
}
