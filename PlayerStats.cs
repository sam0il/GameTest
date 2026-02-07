using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [Header("Health")]
    public float maxHealth = 100f;
    public float currentHealth;

    [Header("Progression")]
    public int gold = 0;
    public int xp = 0;
    public int xpToNextLevel = 100;
    public int level = 1;

    private Rigidbody rb;

    void Start()
    {
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody>();
    }

    // ---------------- HEALTH ----------------
    public void TakeDamage(float damage, Vector3 hitDirection, float knockbackForce = 5f)
    {
        currentHealth -= damage;
        hitDirection.y = 0;
        StartCoroutine(ApplyKnockback(hitDirection, knockbackForce));

        if (currentHealth <= 0)
            Die();
    }

    private System.Collections.IEnumerator ApplyKnockback(Vector3 direction, float force)
    {
        float timer = 0;
        float duration = 0.1f;
        while (timer < duration)
        {
            rb.MovePosition(rb.position + direction.normalized * force * Time.deltaTime);
            timer += Time.deltaTime;
            yield return null;
        }
    }

    void Die()
    {
        Debug.Log("Player Died!");
        // TODO: Add restart/respawn logic
    }

    // ---------------- XP & GOLD ----------------
    public void AddXP(int amount)
    {
        xp += amount;
        Debug.Log($"🧠 XP +{amount} (Total: {xp}/{xpToNextLevel})");

        if (xp >= xpToNextLevel)
            LevelUp();
    }

    public void AddGold(int amount)
    {
        gold += amount;
        Debug.Log($"💰 Gold +{amount} (Total: {gold})");
    }

    void LevelUp()
    {
        xp -= xpToNextLevel;
        level++;
        xpToNextLevel = Mathf.RoundToInt(xpToNextLevel * 1.3f);
        maxHealth += 10;
        currentHealth = maxHealth;
        Debug.Log($"⭐ Level Up! Now level {level}");
    }
}
