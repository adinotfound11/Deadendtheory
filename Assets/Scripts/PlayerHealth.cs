using UnityEngine;
using TMPro;

// health and the hp text
public class PlayerHealth : MonoBehaviour
{
    public float maxHealth = 100;
    public TextMeshProUGUI healthText;

    float health;

    void Start()
    {
        health = maxHealth;
        ShowHealth();
    }

    // the enemy calls this
    public void TakeDamage(float damage)
    {
        // already dead so stop here
        if (health <= 0)
        {
            return;
        }

        // take damage but not below 0
        health -= damage;
        if (health < 0)
        {
            health = 0;
        }

        ShowHealth();

        // null check for test scenes
        if (health <= 0 && GameManager.instance != null)
        {
            GameManager.instance.Lose();
        }
    }

    // round up so 0 means dead
    void ShowHealth()
    {
        healthText.text = "Health: " + Mathf.CeilToInt(health);
    }
}
