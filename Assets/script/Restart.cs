using UnityEngine;

public class Restart : MonoBehaviour
{
    [SerializeField] private int damage = 3;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<stats>().TakeDamage(damage);
        }
    }
}