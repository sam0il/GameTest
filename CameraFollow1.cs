using UnityEngine;

public class CameraFollow1 : MonoBehaviour
{
    [Header("Target Settings")]
    public Transform target;
    public Vector3 offset = new Vector3(0, 8f, -8f);

    [Header("Follow Settings")]
    public float followSmoothness = 5f;

    [Header("Mouse Settings")]
    public float mouseSensitivity = 3f;
    public float minY = -20f;
    public float maxY = 60f;

    private float yaw;
    private float pitch;

    void Start()
    {
        // Set initial rotation based on offset
        Vector3 angles = Quaternion.LookRotation(-offset).eulerAngles;
        yaw = angles.y;
        pitch = angles.x;
    }

    void LateUpdate()
    {
        if (!target) return;

        HandleMouseInput();
        HandleReset();

        // Rotate offset based on mouse input
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
        Vector3 desiredPosition = target.position + rotation * offset;

        // Smooth follow
        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            followSmoothness * Time.deltaTime
        );

        // Always look at player
        transform.LookAt(target);
    }

    void HandleMouseInput()
    {
        if (Input.GetMouseButton(1)) // Hold Right Mouse Button
        {
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * 100f * Time.deltaTime;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * 100f * Time.deltaTime;

            yaw += mouseX;
            pitch -= mouseY;
            pitch = Mathf.Clamp(pitch, minY, maxY);
        }
    }

    void HandleReset()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            yaw = 0f;
            pitch = 30f; // nice default angle
        }
    }
}
