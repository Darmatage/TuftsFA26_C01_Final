using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMove3D : MonoBehaviour
{
    Animator anim;
    Rigidbody rb;
    public Transform cam;

    [Header("Movement & Jump")]
    public float speed = 6f;
    public float jumpForce = 7f;
    public float turnSmoothTime = 0.1f;
    private float turnSmoothVelocity;

    [Header("Ground Check")]
    public float groundCheckDistance = 1.1f; // Adjust if your player's pivot is at their feet (use 0.2f) or center (use 1.1f)
    public LayerMask groundLayer = ~0; // Checks all layers by default

    void Start()
    {
        anim = gameObject.GetComponentInChildren<Animator>();
        rb = gameObject.GetComponent<Rigidbody>();
        if (cam == null)
        {
            cam = GameObject.FindWithTag("MainCamera").GetComponent<Transform>();
        }
    }

    void Update()
    {
        // 1. Handle Jump (preserves upward Y velocity!)
        if (Input.GetButtonDown("Jump") && IsGrounded())
        {
            Vector3 vel = rb.linearVelocity;
            vel.y = jumpForce;
            rb.linearVelocity = vel;
        }

        // 2. Handle Horizontal Movement
        float horiz = Input.GetAxisRaw("Horizontal");
        float vert = Input.GetAxisRaw("Vertical");
        Vector3 direct = new Vector3(horiz, 0f, vert).normalized;

        if (direct.magnitude >= 0.1f)
        {
            float targetAngle = Mathf.Atan2(direct.x, direct.z) * Mathf.Rad2Deg + cam.eulerAngles.y;
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, turnSmoothTime);
            transform.rotation = Quaternion.Euler(0f, angle, 0f);

            Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            rb.MovePosition(rb.position + moveDir * speed * Time.deltaTime);
            anim.SetBool("Walk", true);
        }
        else
        {
            // ONLY stop horizontal X/Z sliding—keep Y velocity so jumping and gravity work!
            rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
            rb.angularVelocity = Vector3.zero;
            anim.SetBool("Walk", false);
        }
    }

    bool IsGrounded()
    {
        // Cast a short ray straight down, ignoring trigger colliders
        return Physics.Raycast(transform.position + Vector3.up * 0.1f, Vector3.down, groundCheckDistance, groundLayer, QueryTriggerInteraction.Ignore);
    }
}
