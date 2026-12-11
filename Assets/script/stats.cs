// Project: MyPlatformerGame
using UnityEngine;
using UnityEngine.UI;

public class stats : MonoBehaviour
{
    public int score = 0;
    public float timer = 3f;
    public int health = 3;
    public Slider healthBar;

    private int maxHealth;
    private PlayerRespawn playerRespawn;

    void Start()
    {
        maxHealth = health;
        playerRespawn = GetComponent<PlayerRespawn>();

        if (healthBar != null)
        {
            healthBar.maxValue = maxHealth;
            healthBar.value = health;
        }
    }

    void Update()
    {
        if (timer > 0f)
        {
            timer -= Time.deltaTime;
            if (timer < 0f)
            {
                timer = 0f;
            }
        }

        if (health < 0)
        {
            health = 0;
            if (healthBar != null)
            {
                healthBar.value = health;
            }
        }
    }

    public void AddScore(int points)
    {
        score += points;
    }

    public void TakeDamage(int damage)
    {
        health -= damage;

        if (health <= 0)
        {
            health = 0;
            if (healthBar != null)
            {
                healthBar.value = health;
            }

            if (playerRespawn != null)
            {
                playerRespawn.Respawn();
            }
            return;
        }

        if (healthBar != null)
        {
            healthBar.value = health;
        }
    }

    public void ResetHealth()
    {
        health = maxHealth;
        if (healthBar != null)
        {
            healthBar.value = health;
        }
    }
}