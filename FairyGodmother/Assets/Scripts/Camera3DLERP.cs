using UnityEngine;

public class Camera3DLERP : MonoBehaviour
{
    [Header("Target & Offset")]
    public Transform target; // Drag your Player here
    public Vector3 offset = new Vector3(4f, 2f, 0f);
    public float smoothSpeed = 15f;

    [Header("Mouse Orbit")]
    public float mouseSensitivity = 3f;
    public float minPitch = -20f;
    public float maxPitch = 65f;
    public bool holdRightClickToOrbit = false;

    [Header("Scroll Zoom")]
    public float zoomSpeed = 4f;
    public float minDistance = 2f;
    public float maxDistance = 12f;

    private float yaw;
    private float pitch;
    private float currentDistance;

    void Start()
    {
        // Set initial distance and angles from your starting offset
        currentDistance = offset.magnitude;
        Vector3 dir = offset.normalized;
        yaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
        pitch = Mathf.Asin(Mathf.Clamp(dir.y, -0.99f, 0.99f)) * Mathf.Rad2Deg;
    }

    // LateUpdate runs right after Update(), guaranteeing the platform and player have already moved
    void LateUpdate()
    {
        if (target == null) return;

        // 1. Handle Mouse Orbit
        if (!holdRightClickToOrbit || Input.GetMouseButton(1))
        {
            yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
            pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        }

        // 2. Handle Scroll Wheel Zoom
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.001f)
        {
            currentDistance = Mathf.Clamp(currentDistance - scroll * zoomSpeed, minDistance, maxDistance);
        }

        // 3. Calculate desired camera position in world space (ignores platform rotation)
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 desiredPosition = target.position + rotation * (Vector3.back * currentDistance);

        // 4. Smoothly move camera and look at the player
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
        transform.LookAt(target.position + Vector3.up * 1f);
    }
}
