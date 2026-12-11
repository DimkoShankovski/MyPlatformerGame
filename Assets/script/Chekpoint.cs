using UnityEngine;

public class Chekpoint : MonoBehaviour
{
    public SpriteRenderer flag;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            PlayerRespawn respawn = other.GetComponent<PlayerRespawn>();
            if (respawn != null)
            {
                respawn.SetCheckpoint(transform);
            }

            if (flag != null)
            {
                flag.color = Color.green;
            }
        }
    }
}