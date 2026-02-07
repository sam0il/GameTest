using UnityEngine;

public class EnemyDrop : MonoBehaviour
{
    private int goldAmount;
    private int xpAmount;

    public void SetAmounts(int gold, int xp)
    {
        goldAmount = gold;
        xpAmount = xp;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerStats stats = other.GetComponent<PlayerStats>();
            if (stats != null)
            {
                stats.AddGold(goldAmount);
                stats.AddXP(xpAmount);
            }

            Destroy(gameObject);
        }
    }
}
