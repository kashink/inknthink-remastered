using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public enum PauseOption { Continue, Restart, Return }
public class PauseMenuController : MonoBehaviour
{
    [Header("SPRITES")] [SerializeField] private Sprite p1Sprite;
    [SerializeField] private Sprite p2Sprite;

    [Header("SETUP")] [SerializeField] private Image cursorSprite;
    [SerializeField] private float delayToUnlockCursor = 0.2f;
    [SerializeField] private float minVertical = 1f;
    [SerializeField] private float cursorMoveBy = 50f;
    [SerializeField] private float cursorInicialY = 15f;
    [SerializeField] private string startScene;

    private PauseOption pauseOption = PauseOption.Continue;
    private JoystickIndex joystickIndex;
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
        float yInput = Input.GetAxisRaw(ControllerUtils.GetButtomName(this.joystickIndex, PlayerAction.Vertical));
        yInput = yInput >= minVertical || yInput <= (minVertical * -1) ? yInput : 0;
        if (yInput == 0) yInput = Input.GetAxisRaw(ControllerUtils.GetButtomName(this.joystickIndex, PlayerAction.VerticalDPad));

        if (yInput != 0)
        {
            SoundManager.Instance.PlayHover();
            this.cursorUnlocked = false;

            switch (this.pauseOption)
            {
                case PauseOption.Continue:
                    if (yInput < 0) MoveCursor(this.cursorSprite.GetComponent<RectTransform>().localPosition.y - cursorMoveBy, PauseOption.Restart);
                    break;
                case PauseOption.Restart:
                    if (yInput < 0)
                    {
                        MoveCursor(this.cursorSprite.GetComponent<RectTransform>().localPosition.y - cursorMoveBy, PauseOption.Return);
                    }
                    else
                    {
                        MoveCursor(this.cursorSprite.GetComponent<RectTransform>().localPosition.y + cursorMoveBy, PauseOption.Continue);
                    }
                    break;
                case PauseOption.Return:
                    if (yInput > 0) MoveCursor(this.cursorSprite.GetComponent<RectTransform>().localPosition.y + cursorMoveBy, PauseOption.Restart);
                    break;
            }
            return;
        }
    }

    private void ConfirmSelection()
    {
        if (Input.GetButtonDown(ControllerUtils.GetButtomName(this.joystickIndex, PlayerAction.Jump)))
        {

            switch (this.pauseOption)
            {
                case PauseOption.Continue:
                    MenuManager.Instance.Unpause();
                    break;
                case PauseOption.Restart:
                    SoundManager.Instance.PlayConfirm();
                    GameManager.Instance.destroyingScene = true;
                    MenuManager.Instance.ChangeScene(SceneManager.GetActiveScene().name);
                    break;
                case PauseOption.Return:
                    SoundManager.Instance.PlayReturn();
                    GameManager.Instance.destroyingScene = true;
                    MenuManager.Instance.ChangeScene(startScene);
                    break;
            }
        }
    }

    private void MoveCursor(float newY, PauseOption newOption)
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

    public void SetJoystickIndex(JoystickIndex _joystickIndex)
    {
        MoveCursor(this.cursorInicialY, PauseOption.Continue);
        this.joystickIndex = _joystickIndex;
        if (_joystickIndex == JoystickIndex.Joystick1)
        {
            cursorSprite.sprite = this.p1Sprite;
        } else
        {
            cursorSprite.sprite = this.p2Sprite;
        }
    }
}
