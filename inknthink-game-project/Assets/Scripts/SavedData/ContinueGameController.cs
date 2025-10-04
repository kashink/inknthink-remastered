using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ContinueGameController : MonoBehaviour
{
    public static ContinueGameController Instance;

    [Header("CONFIG")] [SerializeField] private string previousScene;

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        if (Input.GetButtonDown(ControllerUtils.GetButtomName(JoystickIndex.Joystick1, PlayerAction.Cancel)) 
            || Input.GetButtonDown(ControllerUtils.GetButtomName(JoystickIndex.Joystick2, PlayerAction.Cancel)))
        {
            SoundManager.Instance.PlayReturn();
            ChangeScene(this.previousScene);
        }
    }

    public void ChangeScene(string _sceneName)
    {
        SceneManager.LoadScene(_sceneName);
    }
}
