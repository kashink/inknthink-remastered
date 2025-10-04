using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UndevGamesPresentsController : MonoBehaviour
{
    [Space()]
    [Header("Config")]
    [SerializeField] string defaultNextScene;
    [SerializeField] float fadeInSpeed = 0.5f;

    bool fadingIn = true;

    void Start()
    {
        if (SteamManager.Initialized) { }

        Cursor.visible = false;

        Color color = GetComponent<Image>().color;
        color.a = 0;
        GetComponent<Image>().color = color;
    }

    void Update()
    {
        if (this.fadingIn)
        {
            Color color = GetComponent<Image>().color;
            color.a += Time.deltaTime * this.fadeInSpeed;
            if (color.a >= 1)
            {
                this.fadingIn = false;
                color.a = 1;
            }
            GetComponent<Image>().color = color;
        }
        else
        {
            Color color = GetComponent<Image>().color;
            color.a -= Time.deltaTime * this.fadeInSpeed;
            GetComponent<Image>().color = color;

            if (color.a <= 0)
            {
                SceneManager.LoadScene(this.defaultNextScene);
            }
        }
    }
}
