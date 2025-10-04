using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class LastDoorController : MonoBehaviour
{
    [Header("SETUP")]
    [SerializeField] public float rotationSpeed;
    [SerializeField] public float shrinkSpeed;
    [SerializeField] public float lightSpeed;
    [SerializeField] public float animationDelay;
    [SerializeField] public float maxLightDistance;

    [SerializeField] public GameObject keysGroup;
    [SerializeField] public GameObject lightController;
    [SerializeField] public List<GameObject> keys;

    [Header("TEXTS")]
    [SerializeField] public Text thanksForPlaying;
    [SerializeField] public Text missingKeys;
    [SerializeField] public float messageDelay;

    [Header("NEXTLEVEL")]
    [SerializeField] private string nextScene;
    [SerializeField] private float delayToNextScene = 5f;
    private float currentDelayToNextScene = 0;

    private bool isActive = false;
    private float pointLightOuterRadius = 0;
    private float rotationAngle = 0;
    private bool lightOut = true;

    void Start()
    {
        this.missingKeys.gameObject.SetActive(false);
        AchievementUtils.GetAchievent(Achievement.COMPLETE_ALL_LEVELS);
        this.thanksForPlaying.gameObject.SetActive(SavedData.collectedKeys.Count < 3);
    }

    void Update()
    {
        if (this.isActive)
        {
            if (this.lightOut)
            {
                this.pointLightOuterRadius += this.lightSpeed * Time.deltaTime;
                this.lightController.GetComponent<UnityEngine.Rendering.Universal.Light2D>().pointLightOuterRadius = this.pointLightOuterRadius;

                if (this.pointLightOuterRadius >= maxLightDistance) this.lightOut = false;
            } else
            {
                this.pointLightOuterRadius -= this.lightSpeed * Time.deltaTime;
                this.lightController.GetComponent<UnityEngine.Rendering.Universal.Light2D>().pointLightOuterRadius = this.pointLightOuterRadius;

                if (this.pointLightOuterRadius <= 0) this.lightOut = true;
            }

            this.rotationAngle += this.rotationSpeed * Time.deltaTime;
            this.keysGroup.gameObject.transform.Rotate(Vector3.forward * rotationAngle);

            float step = this.shrinkSpeed * Time.deltaTime;
            foreach (GameObject key in this.keys)
            {
                key.transform.position = Vector3.MoveTowards(key.transform.position, this.gameObject.transform.position, step);
                key.transform.Rotate(Vector3.forward * rotationAngle * -1);
            }

            HandleCDNextScene();
        }
    }

    void HandleCDNextScene()
    {
        this.currentDelayToNextScene += 1 * Time.deltaTime;

        if (this.currentDelayToNextScene >= this.delayToNextScene)
        {
            this.currentDelayToNextScene = 0;
            MenuManager.Instance.ChangeScene(this.nextScene);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "P1" || collision.gameObject.tag == "P2")
        {
            if (SavedData.collectedKeys.Count >= 3)
            {
                SoundManager.Instance.PlayKeyDoor();
                AchievementUtils.GetAchievent(Achievement.USE_ALL_KEYS);
                this.keysGroup.SetActive(true);
                StartCoroutine(StartAnimation());
            } else
            {
                this.missingKeys.gameObject.SetActive(true);
                StartCoroutine(MessageDelay());
            }
        }
    }

    IEnumerator StartAnimation()
    {
        yield return new WaitForSeconds(this.animationDelay);

        this.isActive = true;
    }

    IEnumerator MessageDelay()
    {
        yield return new WaitForSeconds(this.messageDelay);

        this.missingKeys.gameObject.SetActive(false);
    }
}
