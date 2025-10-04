using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public enum PlayerAction { Horizontal, Vertical, Jump, Cancel, Pause, Change, HorizontalDPad, VerticalDPad }
public static class ControllerUtils
{
    public static ControllerType GetControllerType(JoystickIndex _joystickIndex)
    {
        string[] joystickNames = Input.GetJoystickNames();

        if (joystickNames.Where(name => name.Length > 0).ToArray().Length == 0) return ControllerType.PC;

        int index = (int)_joystickIndex;

        if (joystickNames.Length <= index) return ControllerType.PC;
        if (joystickNames[index] == "") return ControllerType.PC;

        if (joystickNames[index].ToLower().Contains("x"))
        {
            return ControllerType.Xbox;
        }
        else
        {
            return ControllerType.Ps4;
        }
    }

    public static ControllerType GetControllerType(InputType? _inputType)
    {
        string[] joystickNames = Input.GetJoystickNames();

        if (joystickNames.Where(name => name.Length > 0).ToArray().Length == 0) return ControllerType.PC;

        int index = (int)_inputType;

        if (joystickNames.Length <= index) return ControllerType.PC;
        if (joystickNames[index] == "") return ControllerType.PC;

        if (joystickNames[index].ToLower().Contains("x"))
        {
            return ControllerType.Xbox;
        }
        else
        {
            return ControllerType.Ps4;
        }
    }

    public static InputType GetInputType(JoystickIndex _joystickIndex)
    {
        string[] joystickNames = Input.GetJoystickNames();

        if (joystickNames.Where(name => name.Length > 0).ToArray().Length == 0) return InputType.Keyboard;

        int index = (int)_joystickIndex;

        if (joystickNames.Length <= index) return InputType.Keyboard;
        if (joystickNames[index] == "") return InputType.Keyboard;

        if (_joystickIndex == JoystickIndex.Joystick1)
        {
            return InputType.Joystick1;
        }
        else
        {
            return InputType.Joystick2;
        }
    }

    public static string GetButtomName(JoystickIndex _joystickIndex, PlayerAction _action)
    {
        switch (_action)
        {
            case PlayerAction.Horizontal:
                return $"{GetPlayerAxisName(_joystickIndex)}Horizontal";
            case PlayerAction.Vertical:
                return $"{GetPlayerAxisName(_joystickIndex)}Vertical";
            case PlayerAction.HorizontalDPad:
                return $"{GetPlayerButtomName(_joystickIndex)}HorizontalDPad";
            case PlayerAction.VerticalDPad:
                return $"{GetPlayerButtomName(_joystickIndex)}VerticalDPad";
            case PlayerAction.Jump:
                return $"{GetPlayerButtomName(_joystickIndex)}Jump";
            case PlayerAction.Cancel:
                return $"{GetPlayerButtomName(_joystickIndex)}Cancel";
            case PlayerAction.Pause:
                return $"{GetPlayerButtomName(_joystickIndex)}Pause";
            case PlayerAction.Change:
                return $"{GetPlayerButtomName(_joystickIndex)}Change";
        }

        return "";
    }

    public static string GetPlayerAxisName(JoystickIndex _joystickIndex)
    {
        InputType? inputType = _joystickIndex == JoystickIndex.Joystick1 ? SavedData.player1InputType : SavedData.player2InputType;

        switch (inputType)
        {
            case InputType.Keyboard:
                return "Key";
            case InputType.Joystick1:
                return "P1";
            case InputType.Joystick2:
                return "P2";
            default:
                return "";
        }
    }

    public static string GetPlayerButtomName(JoystickIndex _joystickIndex)
    {
        InputType? inputType = _joystickIndex == JoystickIndex.Joystick1 ? SavedData.player1InputType : SavedData.player2InputType;

        switch (inputType)
        {
            case InputType.Keyboard:
                return "Key";
            case InputType.Joystick1:
                switch (GetControllerType(inputType))
                {
                    case ControllerType.Xbox:
                        return $"P1Xbox";
                    default:
                        return $"P1PS";
                }
            case InputType.Joystick2:
                switch (GetControllerType(inputType))
                {
                    case ControllerType.Xbox:
                        return $"P2Xbox";
                    default:
                        return $"P2PS";
                }
            default:
                return "";
        }
    }

    public static string GetJoystickName(JoystickIndex _joystickIndex)
    {
        string joystickIdentifier = _joystickIndex == JoystickIndex.Joystick1 ? "P1" : "P2";

        switch (GetControllerType(_joystickIndex))
        {
            case ControllerType.Xbox:
                return $"{joystickIdentifier}Xbox";
            case ControllerType.PC:
                return "Key";
            default:
                return $"{joystickIdentifier}PS";
        }
    }
}
