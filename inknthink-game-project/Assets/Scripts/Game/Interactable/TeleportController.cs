using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TeleportController : MonoBehaviour
{
    [Header("SETUP")]
    [SerializeField] public GameObject teleportTo;
    [SerializeField] public JoystickIndex joystickIndex;

    float yOffset = 1f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == PlayerTag())
        {
            if (!collision.gameObject.GetComponent<PlayerController>().canTeleport) return;

            SoundManager.Instance.PlayTeleport();
            Vector3 pos = this.teleportTo.transform.position;
            pos.y += yOffset;
            collision.gameObject.GetComponent<PlayerController>().Teleport(pos);
        }
    }

    private string PlayerTag()
    {
        return this.joystickIndex == JoystickIndex.Joystick1 ? "P1" : "P2";
    }
}
