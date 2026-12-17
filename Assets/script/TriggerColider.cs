using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
public class TriggerColider : MonoBehaviour
{
    public static int totalCoins = 0;
    public int value = 10;
    private bool isCollected = false;

    private void Reset()
    {
        EnsureTrigger();
    }

    private void Awake()
    {
        EnsureTrigger();
    }

    private void EnsureTrigger()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.isTrigger = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryCollect(other.gameObject, other.attachedRigidbody);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryCollect(collision.gameObject, collision.rigidbody);
    }

    private void TryCollect(GameObject otherObj, Rigidbody2D attachedRb)
    {
        if (isCollected) return;

        bool isPlayer = otherObj.CompareTag("Player") ||
                        (attachedRb != null && attachedRb.CompareTag("Player"));

        if (!isPlayer) return;

        isCollected = true;
        totalCoins++;

        stats playerStats = otherObj.GetComponent<stats>();
        if (playerStats == null && attachedRb != null)
        {
            playerStats = attachedRb.GetComponent<stats>();
        }
        if (playerStats == null)
        {
            playerStats = FindFirstObjectByType<stats>();
        }

        if (playerStats != null)
        {
            playerStats.AddScore(value);
        }
        else
        {
            Debug.LogWarning("stats script not found in scene! Attach stats.cs to a GameObject.");
        }

        Destroy(gameObject);
    }
}
