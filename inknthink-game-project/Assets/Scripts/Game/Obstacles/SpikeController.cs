using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpikeController : MonoBehaviour
{
    [Header("CONFIG")] [SerializeField] private float rayHitDelay = 0.5f;
    private float currentRayHitDelay = 0;
    private bool rayHitPlayer = false;
    private string playerHitted = "";

    private void Update()
    {
        HandleCleanHit();

        Vector3 pos = this.transform.position + (Vector3.up / 2);
        Debug.DrawRay(pos, Vector3.up * 10, Color.red);
        RaycastHit2D hit1 = Physics2D.Raycast(pos, Vector3.up * 10, 10);
        pos.x -= 0.8f;
        Debug.DrawRay(pos, Vector3.up * 10, Color.red);
        RaycastHit2D hit2 = Physics2D.Raycast(pos, Vector3.up * 10, 10);
        pos.x += 1.6f;
        Debug.DrawRay(pos, Vector3.up * 10, Color.red);
        RaycastHit2D hit3 = Physics2D.Raycast(pos, Vector3.up * 10, 10);

        if (hit1)
        {
            if (hit1.collider.gameObject.tag == "P1" || hit1.collider.gameObject.tag == "P2")
            {
                this.playerHitted = hit1.collider.gameObject.tag;
                HitPlayer();
                return;
            }
        }

        if (hit2)
        {
            if (hit2.collider.gameObject.tag == "P1" || hit2.collider.gameObject.tag == "P2")
            {
                this.playerHitted = hit2.collider.gameObject.tag;
                HitPlayer();
                return;
            }
        }

        if (hit3)
        {
            if (hit3.collider.gameObject.tag == "P1" || hit3.collider.gameObject.tag == "P2")
            {
                this.playerHitted = hit3.collider.gameObject.tag;
                HitPlayer();
                return;
            }
        }
    }

    private void HitPlayer()
    {
        this.rayHitPlayer = true;
        this.currentRayHitDelay = 0;
    }

    private void HandleCleanHit()
    {
        if (!this.rayHitPlayer) return;

        this.currentRayHitDelay += 1 * Time.deltaTime;

        if (this.currentRayHitDelay >= this.rayHitDelay)
        {
            this.currentRayHitDelay = 0;
            this.rayHitPlayer = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.transform.position.y <= this.transform.position.y && (!this.rayHitPlayer || (this.rayHitPlayer && this.playerHitted != collision.gameObject.tag))) return;
        if (collision.gameObject.tag != "P1" && collision.gameObject.tag != "P2") return;
        if (collision.gameObject.GetComponent<PlayerController>()._currentVerticalSpeed >= 0 && !this.rayHitPlayer) return;

        collision.gameObject.GetComponent<PlayerController>().PlayerStuck();
    }
}
