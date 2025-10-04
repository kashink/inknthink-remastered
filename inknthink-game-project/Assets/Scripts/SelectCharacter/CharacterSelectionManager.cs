using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CharacterSelectionManager : MonoBehaviour
{
    public static CharacterSelectionManager Instance;

    [Header("CONFIG")] [SerializeField] private string nextScene;
    [SerializeField] private string previousScene;
    [SerializeField] private float delayToUnlockConfirmButtom = 0.2f;
    [SerializeField] private float delayToUnlockReturnButtom = 0.2f;
    [SerializeField] private GameObject startButtom;
    [SerializeField] private GameObject P1JoinArea;
    [SerializeField] private GameObject P2JoinArea;
    [SerializeField] private GameObject P1SelectCharacterArea;
    [SerializeField] private GameObject P2SelectCharacterArea;
    [SerializeField] private GameObject P1SelectCharacterUIArea;
    [SerializeField] private GameObject P2SelectCharacterUIArea;

    private Sprite player1Sprite;
    private Sprite player2Sprite;
    private float currentDelayToUnlockConfirmButtom = 0;
    private float currentDelayToUnlockReturnButtom = 0;
    private bool ConfirmButtomUnlocked = false;
    private bool returnButtomUnlocked = true;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        this.startButtom.SetActive(false);

        SavedData.player1InputType = null;
        SavedData.player2InputType = null;
    }

    private void Update()
    {
        if (this.returnButtomUnlocked && ReturnScenePressed())
        {
            SoundManager.Instance.PlayReturn();
            ChangeScene(this.previousScene);
        }

        if (this.returnButtomUnlocked && RemoveSelectionP1() && this.player1Sprite == null)
        {
            SoundManager.Instance.PlayReturn();
            SavedData.player1InputType = null;
            this.P1JoinArea.SetActive(true);
            this.P1SelectCharacterArea.SetActive(false);
            this.P1SelectCharacterUIArea.SetActive(false);
            this.returnButtomUnlocked = false;
            this.currentDelayToUnlockReturnButtom = 0;
        }

        if (this.returnButtomUnlocked && RemoveSelectionP2() && this.player2Sprite == null)
        {
            SoundManager.Instance.PlayReturn();
            SavedData.player2InputType = null;
            this.P2JoinArea.SetActive(true);
            this.P2SelectCharacterArea.SetActive(false);
            this.P2SelectCharacterUIArea.SetActive(false);
            this.returnButtomUnlocked = false;
            this.currentDelayToUnlockReturnButtom = 0;
        }

        if (!this.returnButtomUnlocked) HandleUnlockReturnButtom();

        if (this.player1Sprite == null && this.player2Sprite == null) return;
        if (this.player1Sprite == null && SavedData.player1InputType != null) return;
        if (this.player2Sprite == null && SavedData.player2InputType != null) return;

        this.startButtom.SetActive(true);
        if (this.ConfirmButtomUnlocked)
        {
            bool jumpPressed = false;
            if (!jumpPressed && SavedData.player1InputType != null)
            {
                jumpPressed = Input.GetButtonDown(ControllerUtils.GetButtomName(JoystickIndex.Joystick1, PlayerAction.Jump));
            }
            if (!jumpPressed && SavedData.player2InputType != null)
            {
                jumpPressed = Input.GetButtonDown(ControllerUtils.GetButtomName(JoystickIndex.Joystick2, PlayerAction.Jump));
            }

            if (jumpPressed)
            {
                SoundManager.Instance.PlayClick();
                SavedData.player1Sprite = this.player1Sprite;
                SavedData.player2Sprite = this.player2Sprite;

                if (SavedData.player1InputType == null) SavedData.joystickIndexSinglePlayer = JoystickIndex.Joystick2;
                if (SavedData.player2InputType == null) SavedData.joystickIndexSinglePlayer = JoystickIndex.Joystick1;

                if (SavedData.p1Female && SavedData.p2Female)
                {
                    AchievementUtils.GetAchievent(Achievement.GIRL_POWER);
                }

                ChangeScene(this.nextScene);
            }
        }
        else
        {
            HandleUnlockConfirmButtom();
        }
    }

    public bool RemoveSelectionP1()
    {
        InputType p1ControllerType = ControllerUtils.GetInputType(JoystickIndex.Joystick1);
        InputType p2ControllerType = ControllerUtils.GetInputType(JoystickIndex.Joystick2);
        if (Input.GetButtonDown($"{ControllerUtils.GetJoystickName(JoystickIndex.Joystick1)}Cancel")
                && SavedData.player1InputType == p1ControllerType)
        {
            return true;
        }
        if (Input.GetButtonDown($"{ControllerUtils.GetJoystickName(JoystickIndex.Joystick2)}Cancel")
                && SavedData.player1InputType == p2ControllerType)
        {
            return true;
        }
        if (Input.GetButtonDown("KeyCancel")
                && SavedData.player1InputType == InputType.Keyboard)
        {
            return true;
        }
        return false;
    }

    public bool RemoveSelectionP2()
    {
        InputType p1ControllerType = ControllerUtils.GetInputType(JoystickIndex.Joystick1);
        InputType p2ControllerType = ControllerUtils.GetInputType(JoystickIndex.Joystick2);
        if (Input.GetButtonDown($"{ControllerUtils.GetJoystickName(JoystickIndex.Joystick1)}Cancel")
                && SavedData.player2InputType == p1ControllerType)
        {
            return true;
        }
        if (Input.GetButtonDown($"{ControllerUtils.GetJoystickName(JoystickIndex.Joystick2)}Cancel")
                && SavedData.player2InputType == p2ControllerType)
        {
            return true;
        }
        if (Input.GetButtonDown("KeyCancel")
                && SavedData.player2InputType == InputType.Keyboard)
        {
            return true;
        }
        return false;
    }

    public bool ReturnScenePressed()
    {
        InputType p1ControllerType = ControllerUtils.GetInputType(JoystickIndex.Joystick1);
        InputType p2ControllerType = ControllerUtils.GetInputType(JoystickIndex.Joystick2);
        if (Input.GetButtonDown($"{ControllerUtils.GetJoystickName(JoystickIndex.Joystick1)}Cancel")
                && ((SavedData.player1InputType == null && SavedData.player2InputType != p1ControllerType)
                    || (SavedData.player2InputType == null && SavedData.player1InputType != p1ControllerType)))
        {
            return true;
        }
        if (Input.GetButtonDown($"{ControllerUtils.GetJoystickName(JoystickIndex.Joystick2)}Cancel")
                && ((SavedData.player1InputType == null && SavedData.player2InputType != p2ControllerType)
                    || (SavedData.player2InputType == null && SavedData.player1InputType != p2ControllerType)))
        {
            return true;
        }
        if (Input.GetButtonDown("KeyCancel")
                && ((SavedData.player1InputType == null && SavedData.player2InputType != InputType.Keyboard)
                    || (SavedData.player2InputType == null && SavedData.player1InputType != InputType.Keyboard)))
        {
            return true;
        }
        return false;
    }

    public void SetCharacterSelection(JoystickIndex joystickIndex, Sprite sprite)
    {
        this.returnButtomUnlocked = false;
        if (joystickIndex == JoystickIndex.Joystick1)
        {
            this.player1Sprite = sprite;
        }
        else
        {
            this.player2Sprite = sprite;
        }

        if (sprite == null)
        {
            this.startButtom.SetActive(false);
            this.currentDelayToUnlockConfirmButtom = 0;
            this.ConfirmButtomUnlocked = false;
        }
    }

    void HandleUnlockConfirmButtom()
    {
        this.currentDelayToUnlockConfirmButtom += 1 * Time.deltaTime;

        if (this.currentDelayToUnlockConfirmButtom >= this.delayToUnlockConfirmButtom)
        {
            this.currentDelayToUnlockConfirmButtom = 0;
            this.ConfirmButtomUnlocked = true;
        }
    }

    void HandleUnlockReturnButtom()
    {
        this.currentDelayToUnlockReturnButtom += 1 * Time.deltaTime;

        if (this.currentDelayToUnlockReturnButtom >= this.delayToUnlockReturnButtom)
        {
            this.currentDelayToUnlockReturnButtom = 0;
            this.returnButtomUnlocked = true;
        }
    }

    private void ChangeScene(string _sceneName)
    {
        SceneManager.LoadScene(_sceneName);
    }
}
