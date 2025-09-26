using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 5;
    public int health;

    void Start()
    {
        health = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        health = Mathf.Clamp(health, 0, maxHealth);

        Debug.Log("Player took damage! Current health: " + health);

        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        GameOverManager gameOver = Object.FindFirstObjectByType<GameOverManager>();
        if (gameOver != null)
        {
            gameOver.ShowGameOver();
        }

        gameObject.SetActive(false);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Hazard"))
        {
            TakeDamage(1);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Hazard"))
        {
            TakeDamage(1);
        }
    }
}
