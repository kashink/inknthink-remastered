using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WaitToChangeSceneController : MonoBehaviour
{
    [Space()]
    [Header("Config")]
    [SerializeField] string defaultNextScene;
    [SerializeField] float waitPeriod = 4f;
    float currentWaitPeriod = 0;

    void Start()
    {
        Cursor.visible = false;
    }

    void Update()
    {
        this.currentWaitPeriod += Time.deltaTime;
        if (this.currentWaitPeriod >= this.waitPeriod)
        {
            SceneManager.LoadScene(this.defaultNextScene);
        }
    }
}
