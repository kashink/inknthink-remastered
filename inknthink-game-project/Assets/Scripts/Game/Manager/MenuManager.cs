using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class MenuManager : MonoBehaviour
{
    public static MenuManager Instance;

    [Header("VICTORY")] [SerializeField] private GameObject victoryArea;
    [SerializeField] private UnityEngine.Rendering.Universal.Light2D levelLight;
    [SerializeField] private GameObject gameArea;
    [SerializeField] private float delayToUnlockConfirmButtom = 0.2f;
    [SerializeField] private string nextScene;
    private float currentDelayToUnlockConfirmButtom = 0;
    private bool buttomConfirmUnlocked = false;

    [Header("PAUSE")] [SerializeField] private GameObject pausedArea;
    [SerializeField] private float delayToUnlockPauseButtom = 0.2f;
    private float currentDelayToUnlockPauseButtom = 0;
    private bool buttomPauseUnlocked = false;
    private JoystickIndex pausedByJoystick;

    [Header("RECONNECT CONTROLLER")] [SerializeField] private GameObject controllerDisconnectedArea;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        this.victoryArea.SetActive(false);
        this.pausedArea.SetActive(false);
        this.controllerDisconnectedArea.SetActive(false);
    }

    private void Update()
    {
        switch (GameManager.Instance.gameState)
        {
            case GameState.GameRunning:
                if (!this.buttomPauseUnlocked)
                {
                    HandleUnlockPauseButtom();
                    return;
                }

                bool p1Paused = false;
                bool p2Paused = false;
                if (!p1Paused && SavedData.player1InputType != null)
                {
                    p1Paused = Input.GetButtonDown(ControllerUtils.GetButtomName(JoystickIndex.Joystick1, PlayerAction.Pause));
                }
                if (!p2Paused && SavedData.player2InputType != null)
                {
                    p2Paused = Input.GetButtonDown(ControllerUtils.GetButtomName(JoystickIndex.Joystick2, PlayerAction.Pause));
                }
                if (p1Paused || p2Paused)
                {
                    if (p1Paused)
                    {
                        this.pausedByJoystick = JoystickIndex.Joystick1;
                    } else
                    {
                        this.pausedByJoystick = JoystickIndex.Joystick2;
                    }
                    this.buttomPauseUnlocked = false;
                    GameManager.Instance.ChangeState(GameState.Paused);
                }
                break;
            case GameState.Victory:
                break;
            case GameState.GameOver:
                break;
            case GameState.ResumeScreen:
                if (!this.buttomConfirmUnlocked)
                {
                    HandleUnlockConfirmButtom();
                }
                else
                {
                    bool confirmed = false;
                    if (!confirmed && SavedData.player1InputType != null)
                    {
                        confirmed = Input.GetButtonDown(ControllerUtils.GetButtomName(JoystickIndex.Joystick1, PlayerAction.Jump));
                    }
                    if (!confirmed && SavedData.player2InputType != null)
                    {
                        confirmed = Input.GetButtonDown(ControllerUtils.GetButtomName(JoystickIndex.Joystick2, PlayerAction.Jump));
                    }
                    if (confirmed)
                    {
                        SoundManager.Instance.PlayClick();
                        if (ScoreManager.Instance.countComplete)
                        {
                            ChangeScene(this.nextScene);
                        }
                        else
                        {
                            this.buttomConfirmUnlocked = false;
                            ScoreManager.Instance.resumeCount = true;
                        }
                    }
                }
                break;
            case GameState.Paused:
                if (!this.buttomPauseUnlocked)
                {
                    HandleUnlockPauseButtom();
                    return;
                }
                HandleGamePaused();
                break;
        }
    }

    public void ShowControllerDisconnected(JoystickIndex joystickIndex)
    {
        this.controllerDisconnectedArea.GetComponent<ReconnectController>().SetText(joystickIndex == JoystickIndex.Joystick1 ? "1" : "2");
        this.controllerDisconnectedArea.SetActive(true);
    }

    public void HideControllerDisconnected()
    {
        this.controllerDisconnectedArea.SetActive(false);
    }

    private void HandleGamePaused()
    {
        if (Input.GetButtonDown(ControllerUtils.GetButtomName(this.pausedByJoystick, PlayerAction.Pause))
                || Input.GetButtonDown(ControllerUtils.GetButtomName(this.pausedByJoystick, PlayerAction.Cancel)))
        {
            Unpause();
            return;
        }
    }

    public void Unpause()
    {
        SoundManager.Instance.RemovePauseVCA();
        SoundManager.Instance.PlayContinueSFX();
        this.buttomPauseUnlocked = false;
        this.pausedArea.SetActive(false);
        GameManager.Instance.ChangeState(GameState.GameRunning);
    }

    public void Pause()
    {
        SoundManager.Instance.StartPauseVCA();
        SoundManager.Instance.PlayClick();
        this.pausedArea.GetComponent<PauseMenuController>().SetJoystickIndex(this.pausedByJoystick);
        this.pausedArea.SetActive(true);
    }

    public void Victory()
    {
        if (this.levelLight != null) this.levelLight.intensity = 0.8f;
        SoundManager.Instance.StartPauseVCA();
        this.gameArea.SetActive(false);
        this.victoryArea.SetActive(true);
    }

    void HandleUnlockPauseButtom()
    {
        this.currentDelayToUnlockPauseButtom += 1 * Time.deltaTime;

        if (this.currentDelayToUnlockPauseButtom >= this.delayToUnlockPauseButtom)
        {
            this.currentDelayToUnlockPauseButtom = 0;
            this.buttomPauseUnlocked = true;
        }
    }

    void HandleUnlockConfirmButtom()
    {
        this.currentDelayToUnlockConfirmButtom += 1 * Time.deltaTime;

        if (this.currentDelayToUnlockConfirmButtom >= this.delayToUnlockConfirmButtom)
        {
            this.currentDelayToUnlockConfirmButtom = 0;
            this.buttomConfirmUnlocked = true;
        }
    }

    public void ChangeScene(string _sceneName)
    {
        SoundManager.Instance.RemovePauseVCA();
        SceneManager.LoadScene(_sceneName);
    }
}
