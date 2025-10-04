using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Linq;

public class KeepBetweenScenes : MonoBehaviour
{
    [Header("INPUTS")] [SerializeField] private List<string> sceneList;
    [SerializeField] private bool destroyDiplicate;

    private int index = 0;

    private void Awake()
    {
        int totalObject = FindObjectsOfType<KeepBetweenScenes>().Where(c => c.gameObject.name == this.gameObject.name).ToArray().Count();
        if (totalObject > 1 && this.index == 0 && this.destroyDiplicate)
        {
            Destroy(this.gameObject);
        }
        else
        {
            this.index++;
            DontDestroyOnLoad(transform.gameObject);
        }
    }

    private void Update()
    {
        if (this.sceneList.Contains(SceneManager.GetActiveScene().name) || this.sceneList.Count == 0) return;

        Destroy(this.gameObject);
    }

    public void DestroyAfter(float interval)
    {
        Destroy(this.gameObject, interval);
    }
}
