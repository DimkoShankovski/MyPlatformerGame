using System.Collections;
using UnityEngine;

public class FakePortal : MonoBehaviour
{
    [SerializeField] private Vector2 targetPosition = new Vector2(-8.32f, -2.15f);
    [SerializeField] private float animationDuration = 0.25f;

    private bool isTeleporting = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isTeleporting && other.gameObject.CompareTag("Player"))
        {
            StartCoroutine(TeleportWithAnimation(other.gameObject));
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isTeleporting && collision.gameObject.CompareTag("Player"))
        {
            StartCoroutine(TeleportWithAnimation(collision.gameObject));
        }
    }

    private IEnumerator TeleportWithAnimation(GameObject player)
    {
        isTeleporting = true;

        Vector3 originalScale = player.transform.localScale;
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }

        float timer = 0f;
        while (timer < animationDuration)
        {
            timer += Time.deltaTime;
            player.transform.localScale = Vector3.Lerp(originalScale, Vector3.zero, timer / animationDuration);
            yield return null;
        }

        player.transform.position = new Vector3(targetPosition.x, targetPosition.y, player.transform.position.z);

        timer = 0f;
        while (timer < animationDuration)
        {
            timer += Time.deltaTime;
            player.transform.localScale = Vector3.Lerp(Vector3.zero, originalScale, timer / animationDuration);
            yield return null;
        }

        player.transform.localScale = originalScale;

        if (rb != null)
        {
            rb.simulated = true;
        }

        isTeleporting = false;
    }
}
