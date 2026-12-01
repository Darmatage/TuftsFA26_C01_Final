using UnityEngine;

public class FloatingBob : MonoBehaviour
{
    [Header("Floating Motion")]
    public float bobHeight = 0.25f;
    public float bobSpeed = 2f;

    [Header("Optional Gentle Spin")]
    public bool rotateSlowly = false;
    public float rotationSpeed = 25f;

    private Vector3 startLocalPos;

    void Start()
    {
        // Remember the local offset inside the Guide_NPC parent
        startLocalPos = transform.localPosition;
    }

    void Update()
    {
        float newY = startLocalPos.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.localPosition = new Vector3(startLocalPos.x, newY, startLocalPos.z);

        if (rotateSlowly)
        {
            transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.Self);
        }
    }
}
