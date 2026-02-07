using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EnemyAI : MonoBehaviour
{
    [Header("Target Settings")]
    public Transform target;

    [Header("Movement Settings")]
    public float moveSpeed = 4f;
    public float stopDistance = 1.5f;

    [Header("Combat Settings")]
    public float damage = 10f;
    public float knockbackForce = 5f;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;

        // ✅ Automatically find player by tag if not set
        if (target == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                target = playerObj.transform;
            else
                Debug.LogWarning("⚠️ EnemyAI could not find object with tag 'Player' in the scene!");
        }
    }

    void FixedUpdate()
    {
        if (!target) return;

        Vector3 direction = (target.position - transform.position).normalized;
        float distance = Vector3.Distance(target.position, transform.position);

        if (distance > stopDistance)
        {
            rb.MovePosition(rb.position + direction * moveSpeed * Time.fixedDeltaTime);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerStats player = collision.gameObject.GetComponent<PlayerStats>();
            if (player != null)
            {
                Vector3 hitDir = (collision.transform.position - transform.position).normalized;
                player.TakeDamage(damage, hitDir);

                // Apply knockback to enemy too
                rb.AddForce(-hitDir * knockbackForce, ForceMode.Impulse);
            }
        }
    }
}
