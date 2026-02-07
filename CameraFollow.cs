using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target Settings")]
    public Transform target;
    public Vector3 offset = new Vector3(0, 8f, -8f);

    [Header("Follow Settings")]
    public float followSmoothness = 5f;

    void LateUpdate()
    {
        if (!target) return;

        // Desired position behind the target
        Vector3 desiredPosition = target.position + offset;

        // Smoothly interpolate to the desired position
        transform.position = Vector3.Lerp(transform.position, desiredPosition, followSmoothness * Time.deltaTime);

        // Always look at the target
        transform.LookAt(target);
    }
}
