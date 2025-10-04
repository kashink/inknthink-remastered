using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public enum SelectModeOption { Normal, Halloween }
public class SelectModeController : MonoBehaviour
{
    [Header("SPRITES")] [SerializeField] private Sprite p1Sprite;
    [SerializeField] private Sprite p2Sprite;

    [Header("SETUP")] [SerializeField] private Image cursorSprite;
    [SerializeField] private float delayToUnlockCursor = 0.2f;
    [SerializeField] private float minVertical = 1f;
    [SerializeField] private float cursorMoveBy = 50f;
    [SerializeField] private string nextSceneForSavedGame;
    [SerializeField] private string nextSceneNormalMode;
    [SerializeField] private string nextSceneHalloweenMode;

    private SelectModeOption pauseOption = SelectModeOption.Normal;
    private float currentDelayToUnlockCursor = 0;
    private bool cursorUnlocked = true;

    void Update()
    {
        if (!this.cursorUnlocked)
        {
            HandleUnlockCursor();
            return;
        }

        MoveCursor();
        ConfirmSelection();
    }

    private void MoveCursor()
    {
        float yInput = 0;

        if (SavedData.player1InputType != null)
        {
            yInput = Input.GetAxisRaw(ControllerUtils.GetButtomName(JoystickIndex.Joystick1, PlayerAction.Vertical));
            yInput = yInput >= minVertical || yInput <= (minVertical * -1) ? yInput : 0;
            if (yInput == 0 && SavedData.player1InputType != InputType.Keyboard) yInput = Input.GetAxisRaw(ControllerUtils.GetButtomName(JoystickIndex.Joystick1, PlayerAction.VerticalDPad));
        }

        if (SavedData.player2InputType != null)
        {
            if (yInput == 0)
            {
                yInput = Input.GetAxisRaw(ControllerUtils.GetButtomName(JoystickIndex.Joystick2, PlayerAction.Vertical));
                yInput = yInput >= minVertical || yInput <= (minVertical * -1) ? yInput : 0;
            }
            if (yInput == 0 && SavedData.player2InputType != InputType.Keyboard) yInput = Input.GetAxisRaw(ControllerUtils.GetButtomName(JoystickIndex.Joystick2, PlayerAction.VerticalDPad));
        }

        if (yInput != 0)
        {
            SoundManager.Instance.PlayHover();
            this.cursorUnlocked = false;

            switch (this.pauseOption)
            {
                case SelectModeOption.Normal:
                    if (yInput < 0) MoveCursor(this.cursorSprite.GetComponent<RectTransform>().localPosition.y - cursorMoveBy, SelectModeOption.Halloween);
                    break;
                case SelectModeOption.Halloween:
                    if (yInput > 0) MoveCursor(this.cursorSprite.GetComponent<RectTransform>().localPosition.y + cursorMoveBy, SelectModeOption.Normal);
                    break;
            }
            return;
        }
    }

    private void ConfirmSelection()
    {
        bool confirmPressed = false;

        if (SavedData.player1InputType != null)
        {
            confirmPressed = Input.GetButtonDown(ControllerUtils.GetButtomName(JoystickIndex.Joystick1, PlayerAction.Jump));
        }

        if (SavedData.player2InputType != null && !confirmPressed)
        {
            confirmPressed = Input.GetButtonDown(ControllerUtils.GetButtomName(JoystickIndex.Joystick2, PlayerAction.Jump));
        }

        if (confirmPressed)
        {
            SavedData.gameMode = this.pauseOption;

            switch (this.pauseOption)
            {
                case SelectModeOption.Normal:
                    if (SavedData.currentLevel != "")
                    {
                        SoundManager.Instance.PlayClick();
                        ContinueGameController.Instance.ChangeScene(this.nextSceneForSavedGame);
                    } else
                    {
                        SoundManager.Instance.PlayStartGame();
                        ContinueGameController.Instance.ChangeScene(this.nextSceneNormalMode);
                    }
                    break;
                case SelectModeOption.Halloween:
                    if (SavedData.currentLevelHalloween != "")
                    {
                        SoundManager.Instance.PlayClick();
                        ContinueGameController.Instance.ChangeScene(this.nextSceneForSavedGame);
                    }
                    else
                    {
                        SoundManager.Instance.PlayStartGame();
                        ContinueGameController.Instance.ChangeScene(this.nextSceneHalloweenMode);
                    }
                    break;
            }
        }
    }

    private void MoveCursor(float newY, SelectModeOption newOption)
    {
        this.pauseOption = newOption;
        Vector3 localPosition = this.cursorSprite.GetComponent<RectTransform>().localPosition;
        this.cursorSprite.GetComponent<RectTransform>().localPosition = new Vector3(localPosition.x, newY, localPosition.z);
    }

    void HandleUnlockCursor()
    {
        this.currentDelayToUnlockCursor += 1 * Time.deltaTime;

        if (this.currentDelayToUnlockCursor >= this.delayToUnlockCursor)
        {
            this.currentDelayToUnlockCursor = 0;
            this.cursorUnlocked = true;
        }
    }
}
