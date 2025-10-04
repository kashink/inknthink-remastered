using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoadingIcon : MonoBehaviour
{
    [Header("SETUP")]
    [SerializeField] public float maxScale = 1;
    [SerializeField] public float minScale = 0.8f;
    [SerializeField] public float shrinkSpeed = 0.2f;
    [SerializeField] public float rotationSpeed = 80;
    [SerializeField] public float destroyAfter = 5;
    [SerializeField] public bool keysLevel = false;

    [SerializeField] public GameObject firstLevelText;

    private bool shrinking = true;

    void Start()
    {
        if (this.keysLevel && SavedData.collectedKeys.Count < 3)
        {
            Destroy(this.gameObject);
            return;
        }

        Destroy(this.gameObject, this.destroyAfter);

        if (this.firstLevelText != null) Destroy(this.firstLevelText, this.destroyAfter);
    }

    void Update()
    {
        float newScale = this.transform.localScale.x;
        if (this.shrinking)
        {
            newScale -= this.shrinkSpeed * Time.deltaTime;

            if (newScale <= this.minScale) this.shrinking = false;
        } else
        {
            newScale += this.shrinkSpeed * Time.deltaTime;

            if (newScale >= this.maxScale) this.shrinking = true;
        }

        this.transform.localScale = new Vector3(newScale, newScale, this.transform.localScale.z);

        transform.Rotate(Vector3.forward * this.rotationSpeed * Time.deltaTime);
    }
}
