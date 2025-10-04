using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerJoinController : MonoBehaviour
{
    public static CharacterSelectionManager Instance;

    [Header("CONFIG")]
    [SerializeField] private JoystickIndex joystickIndex;
    [SerializeField] private float delayToUnlockSelection = 0.2f;

    [Header("SELECT CHARACTER AREA")]
    [SerializeField] private GameObject selectCharacterArea;
    [SerializeField] private GameObject selectCharacterUIArea;

    private bool unlocked = false;

    void Start()
    {
        this.selectCharacterArea.SetActive(false);
        this.selectCharacterUIArea.SetActive(false);

        this.unlocked = this.joystickIndex == JoystickIndex.Joystick1;
    }

    void Update()
    {
        if (!this.unlocked)
        {
            if (SavedData.player1InputType != null) StartCoroutine(UnlockSelection());
            return;
        }

        if (SavedData.player1InputType == null && SavedData.player2InputType == null && this.joystickIndex == JoystickIndex.Joystick2)
        {
            this.unlocked = false;
            return;
        }

        InputType p1ControllerType = ControllerUtils.GetInputType(JoystickIndex.Joystick1);
        InputType p2ControllerType = ControllerUtils.GetInputType(JoystickIndex.Joystick2);
        if (SavedData.player1InputType == null)
        {
            if (Input.GetButtonDown($"{ControllerUtils.GetJoystickName(JoystickIndex.Joystick1)}Jump") && SavedData.player2InputType != p1ControllerType)
            {
                SavedData.player1InputType = p1ControllerType;
                ActivePlayer();
                return;
            }
            if (Input.GetButtonDown($"{ControllerUtils.GetJoystickName(JoystickIndex.Joystick2)}Jump") && SavedData.player2InputType != p2ControllerType)
            {
                SavedData.player1InputType = p2ControllerType;
                ActivePlayer();
                return;
            }
            if (Input.GetButtonDown("KeyJump") && SavedData.player2InputType != InputType.Keyboard)
            {
                SavedData.player1InputType = InputType.Keyboard;
                ActivePlayer();
                return;
            }
        } else if (SavedData.player2InputType == null)
        {
            if (Input.GetButtonDown($"{ControllerUtils.GetJoystickName(JoystickIndex.Joystick1)}Jump") && SavedData.player1InputType != p1ControllerType)
            {
                SavedData.player2InputType = p1ControllerType;
                ActivePlayer();
                return;
            }
            if (Input.GetButtonDown($"{ControllerUtils.GetJoystickName(JoystickIndex.Joystick2)}Jump") && SavedData.player1InputType != p2ControllerType)
            {
                SavedData.player2InputType = p2ControllerType;
                ActivePlayer();
                return;
            }
            if (Input.GetButtonDown("KeyJump") && SavedData.player1InputType != InputType.Keyboard)
            {
                SavedData.player2InputType = InputType.Keyboard;
                ActivePlayer();
                return;
            }
        }
    }

    IEnumerator UnlockSelection()
    {
        yield return new WaitForSeconds(delayToUnlockSelection);

        this.unlocked = true;
    }

    private void ActivePlayer()
    {
        SoundManager.Instance.PlayClick();

        this.selectCharacterArea.GetComponent<SelectCharacter>().ResetConfig();
        this.selectCharacterArea.SetActive(true);
        this.selectCharacterUIArea.SetActive(true);
        this.gameObject.SetActive(false);
    }
}
