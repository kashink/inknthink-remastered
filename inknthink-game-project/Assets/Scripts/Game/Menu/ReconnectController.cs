using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ReconnectController : MonoBehaviour
{
    [Header("SETUP")] [SerializeField] private Text textArea;
    [SerializeField] private string message;
    [SerializeField] private string stringToReplace = "{INDEX}";

    public void SetText(string _playerIndex)
    {
        this.textArea.text = this.message.Replace(this.stringToReplace, _playerIndex);
    }
}
