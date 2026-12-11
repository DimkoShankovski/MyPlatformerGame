using UnityEngine;

public class TriggerColider : MonoBehaviour
{
    public int value = 10;
    private bool isCollected = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isCollected) return;

        bool isPlayer = other.CompareTag("Player") ||
                        (other.attachedRigidbody != null && other.attachedRigidbody.CompareTag("Player"));

        if (isPlayer)
        {
            isCollected = true;

            stats playerStats = other.GetComponent<stats>();
            if (playerStats == null && other.attachedRigidbody != null)
            {
                playerStats = other.attachedRigidbody.GetComponent<stats>();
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
}