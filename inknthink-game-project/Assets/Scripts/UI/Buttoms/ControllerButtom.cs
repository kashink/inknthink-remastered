using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum ControllerType { Ps4, Xbox, PC }
public class ControllerButtom : MonoBehaviour
{
    [Header("CONFIG")]
    [SerializeField] private JoystickIndex joystickIndex;
    [SerializeField] private bool useFromActivePlayer = false;
    [SerializeField] private bool showRemainingDevice = false;

    [Header("IMAGES")]
    [SerializeField] private Sprite xboxButtom;
    [SerializeField] private Sprite ps4Buttom;

    [Header("COLORS")]
    [SerializeField] private Color xboxColor;
    [SerializeField] private Color ps4Color;

    [Header("PC")]
    [SerializeField] private Text textMessage;
    [SerializeField] private GameObject pcButtom;

    [Header("TEXTS")]
    [SerializeField] private string joystickMessage;
    [SerializeField] private string pcMessage;

    private ControllerType controllerType;
    void Update()
    {
        this.controllerType = ControllerUtils.GetControllerType(this.joystickIndex);

        if (this.useFromActivePlayer)
        {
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
            } else if (this.joystickIndex == JoystickIndex.Joystick2 && SavedData.player2InputType != null)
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
            } else if (this.joystickIndex == JoystickIndex.Joystick1 && SavedData.player2InputType != null)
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
        } else if (this.showRemainingDevice)
        {
            if (this.joystickIndex == JoystickIndex.Joystick2 && SavedData.player1InputType != null)
            {
                ControllerType p1ControllerType = ControllerUtils.GetControllerType(JoystickIndex.Joystick1);

                if ((!(p1ControllerType == ControllerType.PC) && SavedData.player1InputType == InputType.Keyboard)
                    || ((p1ControllerType == ControllerType.PC) && SavedData.player1InputType != InputType.Keyboard))
                {
                    this.controllerType = ControllerUtils.GetControllerType(JoystickIndex.Joystick1);
                }
            } else if (this.joystickIndex == JoystickIndex.Joystick1 && SavedData.player2InputType != null)
            {
                ControllerType p2ControllerType = ControllerUtils.GetControllerType(JoystickIndex.Joystick2);

                if ((!(p2ControllerType == ControllerType.PC) && SavedData.player2InputType == InputType.Keyboard)
                    || ((p2ControllerType == ControllerType.PC) && SavedData.player2InputType != InputType.Keyboard))
                {
                    this.controllerType = ControllerUtils.GetControllerType(JoystickIndex.Joystick2);
                }
            }
        }

        switch (this.controllerType)
        {
            case ControllerType.Ps4:
                this.pcButtom.SetActive(false);
                this.GetComponent<Image>().enabled = true;
                this.GetComponent<Image>().sprite = this.ps4Buttom;
                this.GetComponent<Image>().color = this.ps4Color;
                this.textMessage.text = this.joystickMessage;
                break;
            case ControllerType.Xbox:
                this.pcButtom.SetActive(false);
                this.GetComponent<Image>().enabled = true;
                this.GetComponent<Image>().sprite = this.xboxButtom;
                this.GetComponent<Image>().color = this.xboxColor;
                this.textMessage.text = this.joystickMessage;
                break;
            case ControllerType.PC:
                this.pcButtom.SetActive(true);
                this.GetComponent<Image>().enabled = false;
                this.textMessage.text = this.pcMessage;
                break;
        }
    }
}
