using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    [SerializeField] private Transform startingSpawnPoint;

    private Vector3 currentRespawnPosition;
    private Rigidbody2D rb;
    private stats playerStats;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerStats = GetComponent<stats>();

        if (startingSpawnPoint != null)
        {
            currentRespawnPosition = startingSpawnPoint.position;
        }
        else
        {
            currentRespawnPosition = transform.position;
        }
    }

    public void SetCheckpoint(Transform newCheckpoint)
    {
        currentRespawnPosition = newCheckpoint.position;
    }

    public void Respawn()
    {
        transform.position = currentRespawnPosition;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        if (playerStats != null)
        {
            playerStats.ResetHealth();
        }
    }
}