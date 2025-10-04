using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialController : MonoBehaviour
{
    [Header("CONFIG")]
    [SerializeField] private JoystickIndex joystickIndex;
    [SerializeField] private bool justFor1Player = false;

    [Header("IMAGES")]
    [SerializeField] private Sprite xboxSign;
    [SerializeField] private Sprite ps4Sign;
    [SerializeField] private Sprite pcSign;

    private ControllerType controllerType;

    private void Start()
    {
        if (SavedData.player1InputType != null && SavedData.player2InputType != null && this.justFor1Player) this.gameObject.SetActive(false);    
    }

    void Update()
    {
        this.controllerType = ControllerUtils.GetControllerType(this.joystickIndex);

        if (this.joystickIndex == JoystickIndex.Joystick1 && SavedData.player1InputType != null)
        {
            switch (SavedData.player1InputType)
            {
                case InputType.Joystick1:
                    this.controllerType = ControllerUtils.GetControllerType(JoystickIndex.Joystick1);
                    break;
                case InputType.Joystick2:
                    this.controllerType = ControllerUtils.GetControllerType(JoystickIndex.Joystick2);
                    break;
                case InputType.Keyboard:
                    this.controllerType = ControllerType.PC;
                    break;
            }
        }
        else if (this.joystickIndex == JoystickIndex.Joystick2 && SavedData.player2InputType != null)
        {
            switch (SavedData.player2InputType)
            {
                case InputType.Joystick1:
                    this.controllerType = ControllerUtils.GetControllerType(JoystickIndex.Joystick1);
                    break;
                case InputType.Joystick2:
                    this.controllerType = ControllerUtils.GetControllerType(JoystickIndex.Joystick2);
                    break;
                case InputType.Keyboard:
                    this.controllerType = ControllerType.PC;
                    break;
            }
        }
        else if (this.joystickIndex == JoystickIndex.Joystick1 && SavedData.player2InputType != null)
        {
            switch (SavedData.player2InputType)
            {
                case InputType.Joystick1:
                    this.controllerType = ControllerUtils.GetControllerType(JoystickIndex.Joystick1);
                    break;
                case InputType.Joystick2:
                    this.controllerType = ControllerUtils.GetControllerType(JoystickIndex.Joystick2);
                    break;
                case InputType.Keyboard:
                    this.controllerType = ControllerType.PC;
                    break;
            }
        }
        else if (this.joystickIndex == JoystickIndex.Joystick2 && SavedData.player1InputType != null)
        {
            switch (SavedData.player1InputType)
            {
                case InputType.Joystick1:
                    this.controllerType = ControllerUtils.GetControllerType(JoystickIndex.Joystick1);
                    break;
                case InputType.Joystick2:
                    this.controllerType = ControllerUtils.GetControllerType(JoystickIndex.Joystick2);
                    break;
                case InputType.Keyboard:
                    this.controllerType = ControllerType.PC;
                    break;
            }
        }

        switch (this.controllerType)
        {
            case ControllerType.Ps4:
                this.GetComponent<SpriteRenderer>().sprite = this.ps4Sign;
                break;
            case ControllerType.Xbox:
                this.GetComponent<SpriteRenderer>().sprite = this.xboxSign;
                break;
            case ControllerType.PC:
                this.GetComponent<SpriteRenderer>().sprite = this.pcSign;
                break;
        }
    }
}
