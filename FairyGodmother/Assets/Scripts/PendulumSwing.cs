using UnityEngine;

public class PendulumSwing : MonoBehaviour
{
    [Header("Swing Settings")]
    public float maxAngle = 65f;      // How wide it swings (in degrees)
    public float swingSpeed = 2.5f;   // How fast it swings back and forth
    public float phaseOffset = 0f;    // Stagger timing between multiple pendulums (e.g., 0, 1.5, 3.0)

    [Header("Swing Axis")]
    public Vector3 swingAxis = Vector3.forward; // Z-axis swings left-to-right across a forward walkway

    private Quaternion startRotation;

    void Start()
    {
        startRotation = transform.localRotation;
    }

    void Update()
    {
        // Smooth pendulum motion: slows down at the top edges and moves fastest through the middle!
        float angle = maxAngle * Mathf.Sin((Time.time * swingSpeed) + phaseOffset);
        transform.localRotation = startRotation * Quaternion.AngleAxis(angle, swingAxis);
    }
}
