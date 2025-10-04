using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("SETUP")]
    [SerializeField] public float victoryDelay = 1;
    [SerializeField] public bool lastLevel = false;
    [SerializeField] public bool keysLevel = false;

    public static GameManager Instance;
    public GameState? gameState;
    public bool destroyingScene = false;

    private GameState? previousGameState = null;
    private JoystickIndex controllerDisconnected;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        ChangeState(GameState.GameRunning);

        if ((this.keysLevel && SavedData.collectedKeys.Count < 3) || this.lastLevel)
        {
            switch (SavedData.gameMode)
            {
                case SelectModeOption.Normal:
                    SavedData.currentLevel = "";
                    SavedData.collectedKeys = new List<CollectableKeys>();
                    break;
                case SelectModeOption.Halloween:
                    SavedData.currentLevelHalloween = "";
                    break;
            }
            Game.SaveGame();

            return;
        }

        switch (SavedData.gameMode)
        {
            case SelectModeOption.Normal:
                SavedData.currentLevel = SceneManager.GetActiveScene().name;
                break;
            case SelectModeOption.Halloween:
                SavedData.currentLevelHalloween = SceneManager.GetActiveScene().name;
                break;
        }
        Game.SaveGame();
    }

    private void Update()
    {
        if (this.gameState == GameState.GameRunning)
        {
            if (SavedData.player1InputType == null)
            {
                if (Input.GetButtonDown(ControllerUtils.GetButtomName(JoystickIndex.Joystick2, PlayerAction.Change)))
                {
                    AchievementUtils.GetAchievent(Achievement.CHANGE_CHARACTER_SELECTION);
                    SavedData.player1InputType = SavedData.player2InputType;
                    SavedData.player2InputType = null;
                }
            }
            else if (SavedData.player2InputType == null)
            {
                if (Input.GetButtonDown(ControllerUtils.GetButtomName(JoystickIndex.Joystick1, PlayerAction.Change)))
                {
                    AchievementUtils.GetAchievent(Achievement.CHANGE_CHARACTER_SELECTION);
                    SavedData.player2InputType = SavedData.player1InputType;
                    SavedData.player1InputType = null;
                }
            }
        }

        if (SavedData.player1InputType != null && SavedData.player1InputType != InputType.Keyboard)
        {
            if (SavedData.player1InputType == InputType.Joystick1 && ControllerUtils.GetControllerType(JoystickIndex.Joystick1) == ControllerType.PC)
            {
                ControllerDisconnected(JoystickIndex.Joystick1);
                return;
            }
            if (SavedData.player1InputType == InputType.Joystick2 && ControllerUtils.GetControllerType(JoystickIndex.Joystick2) == ControllerType.PC)
            {
                ControllerDisconnected(JoystickIndex.Joystick2);
                return;
            }
        }

        if (SavedData.player2InputType != null && SavedData.player2InputType != InputType.Keyboard)
        {
            if (SavedData.player2InputType == InputType.Joystick1 && ControllerUtils.GetControllerType(JoystickIndex.Joystick1) == ControllerType.PC)
            {
                ControllerDisconnected(JoystickIndex.Joystick1);
                return;
            }
            if (SavedData.player2InputType == InputType.Joystick2 && ControllerUtils.GetControllerType(JoystickIndex.Joystick2) == ControllerType.PC)
            {
                ControllerDisconnected(JoystickIndex.Joystick2);
                return;
            }
        }

        if (this.previousGameState != null)
        {
            switch (this.gameState)
            {
                case GameState.ControllerDisconnected:
                    MenuManager.Instance.HideControllerDisconnected();
                    break;
            }

            GameState? _state = this.previousGameState;
            this.previousGameState = null;
            ChangeState(_state);

        }
    }

    private void ControllerDisconnected(JoystickIndex joystickIndex)
    {
        if (this.gameState != GameState.ControllerDisconnected)
        {
            this.previousGameState = this.gameState;
            this.controllerDisconnected = joystickIndex;
            ChangeState(GameState.ControllerDisconnected);
        }
    }

    public void ChangeState(GameState? _state)
    {
        this.gameState = _state;

        switch (this.gameState)
        {
            case GameState.GameRunning:
                break;
            case GameState.Victory:
                StartCoroutine(HandleVictoryDelay());
                break;
            case GameState.GameOver:
                break;
            case GameState.ResumeScreen:
                MenuManager.Instance.Victory();
                ScoreManager.Instance.StartCounting();
                break;
            case GameState.Paused:
                MenuManager.Instance.Pause();
                break;
            case GameState.ControllerDisconnected:
                MenuManager.Instance.ShowControllerDisconnected(this.controllerDisconnected);
                break;
        }
    }

    IEnumerator HandleVictoryDelay()
    {
        yield return new WaitForSeconds(victoryDelay);

        ChangeState(GameState.ResumeScreen);
    }
}

public enum GameState
{
    GameRunning = 0,
    Victory = 1,
    GameOver = 2,
    ResumeScreen = 3,
    Paused = 4,
    ControllerDisconnected = 5
}
