using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public float maxHealth = 50f;
    private float currentHealth;
    public int xpDrop = 10;
    public int goldDrop = 5;
    public GameObject dropPrefab;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        if (currentHealth <= 0)
            Die();
    }

    void Die()
    {
        if (dropPrefab != null)
        {
            GameObject drop = Instantiate(dropPrefab, transform.position, Quaternion.identity);
            drop.GetComponent<EnemyDrop>().SetAmounts(goldDrop, xpDrop);
        }

        Destroy(gameObject);
    }
}
