using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class StartButtom : MonoBehaviour
{
    [Header("CONFIG")] [SerializeField] private string nextScene;

    [Header("QUIT GAME")] [SerializeField] private GameObject quitGameArea;
    [SerializeField] private GameObject startGameArea;
    private bool quitGameAreaVisible = false;

    private void Start()
    {
        this.quitGameArea.SetActive(false);

        Game.LoadGame();
    }

    void Update()
    {
        if (!this.quitGameAreaVisible)
        {
            if (CheckStartGamePressed())
            {
                SoundManager.Instance.PlayConfirm();
                SceneManager.LoadScene(this.nextScene);
            }

            if (CheckReturnPressed())
            {
                SoundManager.Instance.PlayReturn();
                this.quitGameAreaVisible = true;
                this.quitGameArea.SetActive(this.quitGameAreaVisible);
                this.startGameArea.SetActive(!this.quitGameAreaVisible);
            }
        } else
        {
            if (CheckReturnPressed())
            {
                SoundManager.Instance.PlayClick();
                this.quitGameAreaVisible = false;
                this.quitGameArea.SetActive(this.quitGameAreaVisible);
                this.startGameArea.SetActive(!this.quitGameAreaVisible);
            }

            if (CheckStartGamePressed())
            {
                Application.Quit();
            }
        }
    }

    private bool CheckStartGamePressed()
    {
        if (Input.GetButtonDown($"{ControllerUtils.GetJoystickName(JoystickIndex.Joystick1)}Jump")
            || Input.GetButtonDown($"{ControllerUtils.GetJoystickName(JoystickIndex.Joystick2)}Jump")
            || Input.GetButtonDown("KeyJump"))
        {
            return true;
        }

        return false;
    }

    private bool CheckReturnPressed()
    {
        if (Input.GetButtonDown($"{ControllerUtils.GetJoystickName(JoystickIndex.Joystick1)}Cancel")
            || Input.GetButtonDown($"{ControllerUtils.GetJoystickName(JoystickIndex.Joystick2)}Cancel")
            || Input.GetButtonDown("KeyCancel"))
        {
            return true;
        }

        return false;
    }
}
