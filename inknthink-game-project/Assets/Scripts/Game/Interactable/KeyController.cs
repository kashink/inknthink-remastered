using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum CollectableKeys { GoldenKey, RedKey, LilacKey }
public class KeyController : MonoBehaviour
{
    [Header("SETUP")]
    [SerializeField] public float movementOffset = 0.5f;
    [SerializeField] public float movementSpeed = 0.5f;
    [SerializeField] public CollectableKeys keyType;

    private float initialPositionY;
    private float OffsetPositionY;

    private bool goingToOffset = true;

    void Start()
    {
        this.initialPositionY = this.transform.position.y;
        this.OffsetPositionY = this.initialPositionY + this.movementOffset;
    }

    void Update()
    {
        Vector3 pos = this.transform.position;
        if (this.goingToOffset)
        {
            this.transform.position = new Vector3(pos.x, pos.y + (this.movementSpeed * Time.deltaTime), pos.z);

            if (this.transform.position.y >= this.OffsetPositionY)
            {
                this.goingToOffset = false;
            }
        } else
        {
            this.transform.position = new Vector3(pos.x, pos.y - (this.movementSpeed * Time.deltaTime), pos.z);

            if (this.transform.position.y <= this.initialPositionY)
            {
                this.goingToOffset = true;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "P1" || collision.gameObject.tag == "P2")
        {
            switch (this.keyType)
            {
                case CollectableKeys.GoldenKey:
                    AchievementUtils.GetAchievent(Achievement.GOLDEN_KEY);
                    break;
                case CollectableKeys.LilacKey:
                    AchievementUtils.GetAchievent(Achievement.LILAC_KEY);
                    break;
                case CollectableKeys.RedKey:
                    AchievementUtils.GetAchievent(Achievement.RED_KEY);
                    break;
            }
            SavedData.collectedKeys.Add(this.keyType);
            SoundManager.Instance.PlayGetKey();
            Destroy(this.gameObject);
        }
    }
}
