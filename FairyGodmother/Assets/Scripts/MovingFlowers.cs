using UnityEngine;

public class MovingFlowers : MonoBehaviour
{
    [Header("Waypoints & Speed")]
    public Transform pointA;
    public Transform pointB;
    public Transform pointC;
    public float speed = 3f;
    public float waitTime = 0.5f;

    private Vector3 targetPos;
    private Vector3 lastPlatformPos;
    private float waitTimer;

    private Rigidbody playerRb;

    void Start()
    {
        if (pointA != null)
        {
            transform.position = pointA.position;
        }
        if (pointB != null)
        {
            targetPos = pointB.position;
        }
        if (pointC != null)
        {
            targetPos = pointC.position;
        }
        lastPlatformPos = transform.position;
    }

    void Update()
    {
        if (pointA == null || pointB == null || pointC == null) return;

        if (waitTimer > 0f)
        {
            waitTimer -= Time.deltaTime;
        }
        else
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);

            if (Vector3.Distance(transform.position, targetPos) < 0.01f)
            {
                targetPos = (targetPos == pointB.position) ? pointA.position : pointB.position;
                waitTimer = waitTime;
            }
        }

        Vector3 platformDelta = transform.position - lastPlatformPos;
        lastPlatformPos = transform.position;

        // Move the Player's Rigidbody smoothly along with the platform
        if (playerRb != null && platformDelta != Vector3.zero)
        {
            playerRb.MovePosition(playerRb.position + platformDelta);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerRb = other.GetComponent<Rigidbody>();
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && other.GetComponent<Rigidbody>() == playerRb)
        {
            playerRb = null;
        }
    }
}
