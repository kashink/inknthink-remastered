using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SinglePlayerIndicatorController : MonoBehaviour
{
    [Header("SETUP")] [SerializeField] private GameObject player1;
    [SerializeField] private GameObject player2;
    [SerializeField] private Sprite spriteP1;
    [SerializeField] private Sprite spriteP2;
    [SerializeField] private float yOffset;
    [SerializeField] private float movementSpeed;

    void Start()
    {
        if (SavedData.player1InputType != null && SavedData.player2InputType != null) this.gameObject.SetActive(false);

        this.GetComponent<SpriteRenderer>().sprite = SavedData.joystickIndexSinglePlayer == JoystickIndex.Joystick1 ? this.spriteP1 : this.spriteP2;

        Vector3 target = SavedData.player1InputType != null ? this.player1.transform.position : this.player2.transform.position;
        target.y = target.y + yOffset;
        this.transform.position = target;
    }

    void Update()
    {
        float step = this.movementSpeed * Time.deltaTime;
        Vector3 target = SavedData.player1InputType != null ? this.player1.transform.position : this.player2.transform.position;
        target.y = target.y + yOffset;
        this.transform.position = Vector3.MoveTowards(transform.position, target, step);
    }
}
