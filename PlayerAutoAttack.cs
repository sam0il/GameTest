using UnityEngine;

public class PlayerAutoAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    public GameObject projectilePrefab;
    public Transform firePoint;
    public float attackRange = 10f;
    public float attackCooldown = 0.5f;
    public LayerMask enemyLayer;

    private float attackTimer;

    void Update()
    {
        attackTimer -= Time.deltaTime;

        if (attackTimer <= 0f)
        {
            Collider[] enemies = Physics.OverlapSphere(transform.position, attackRange, enemyLayer);
            if (enemies.Length > 0)
           // Debug.Log("Enemies detected: " + enemies.Length);
            {
                Transform closestEnemy = GetClosestEnemy(enemies);
                if (closestEnemy != null)
                {
                    ShootAt(closestEnemy);
                    attackTimer = attackCooldown;
                }
            }
        }
    }

    Transform GetClosestEnemy(Collider[] enemies)
    {
        Transform closest = null;
        float minDist = Mathf.Infinity;

        foreach (var enemy in enemies)
        {
            float dist = Vector3.Distance(transform.position, enemy.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                closest = enemy.transform;
            }
        }

        return closest;
    }

    void ShootAt(Transform enemy)
    {
        if (projectilePrefab == null || firePoint == null) 
        {
            Debug.LogWarning("Projectile prefab or firePoint not assigned!");
            return;
        }

        Vector3 dir = (enemy.position - firePoint.position).normalized;
        GameObject proj = Instantiate(projectilePrefab, firePoint.position, Quaternion.LookRotation(dir));
        Rigidbody rb = proj.GetComponent<Rigidbody>();

        if (rb != null)
           rb.linearVelocity = dir * 20f; // instead of rb.linearVelocity


        //Debug.Log("Shot fired at " + enemy.name);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
