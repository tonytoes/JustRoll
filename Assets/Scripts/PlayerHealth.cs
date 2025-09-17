using UnityEngine;

public class PlayerHealth : MonoBehaviour
{

    public float health = 100;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void addHealth(float amount)
    {
        health += amount;
    }

    public void DecreaseHealth(float amount)
    {
        health -= amount;
        if (health <= 0)
        {
            health = 0;
        }
    }
}
