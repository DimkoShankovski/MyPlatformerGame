using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
public class TriggerColider : MonoBehaviour
{
    public static int totalCoins = 0;

    private void Reset()
    {
        // Automatically sets Is Trigger to true when you attach this script in Unity
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.isTrigger = true;
        }
    }

    private void Awake()
    {
        // Guarantees Is Trigger is enabled when Play Mode starts
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.isTrigger = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            CollectCoin();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            CollectCoin();
        }
    }

    private void CollectCoin()
    {
        totalCoins++;
        Debug.Log("Coin picked up! Total coins: " + totalCoins);
        Destroy(gameObject);
    }
}
