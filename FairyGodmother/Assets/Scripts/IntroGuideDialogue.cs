using System.Collections;
using UnityEngine;
using TMPro;

public class IntroGuideDialogue : MonoBehaviour
{
    [Header("UI References")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI speakerNameText;
    public TextMeshProUGUI dialogueBodyText;

    [Header("NPC & Dialogue Lines")]
    public string npcName = "Guide";
    [TextArea(3, 6)]
    public string[] dialogueLines = new string[]
    {
        "Hello Ms. Godmother, I see you're on a mission to get ingredients for your potion! As your trusted helper friend, I figured it wouldn't hurt to give you a refresher of how it works!",
        "Use WASD to traverse the land and find your items, and be sure to watch out for the mud! Touching it ruins your dress, which means game over.",
        "You can also zoom in or out of your player view by using the mouse scroll!",
        "Now, go ahead and try to cross this first crossway. I think I spy one of your ingredients on the other side!"
    };

    [Header("Trigger Settings")]
    public bool playOnGameStart = true;
    public float startDelay = 2.5f;
    public bool playWhenPlayerApproaches = false;
    public bool onlyTriggerOnce = true;
    public KeyCode advanceKey = KeyCode.E;

    [Header("Player & Camera Focus")]
    public MonoBehaviour playerMovementScript;
    public Rigidbody playerRigidbody;
    public Transform mainCamera;
    public MonoBehaviour cameraFollowScript;
    public float focusDistance = 2.5f;
    public float focusHeight = 1.4f;
    public float cameraMoveSpeed = 6f;

    private int currentLineIndex = 0;
    private bool isDialogueActive = false;
    private bool hasTriggered = false;
    private Vector3 initialPosition;

    void Start()
    {
        // Save the stationary starting position so the camera doesn't shake when the Guide bobs
        initialPosition = transform.position;

        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
        }

        if (mainCamera == null && Camera.main != null)
        {
            mainCamera = Camera.main.transform;
        }

        if (playOnGameStart)
        {
            StartCoroutine(StartDialogueWithDelay());
        }
    }

    IEnumerator StartDialogueWithDelay()
    {
        yield return new WaitForSeconds(startDelay);
        StartDialogue();
    }

    void Update()
    {
        if (!isDialogueActive) return;

        // Smoothly center the camera on the Guide's stationary starting spot
        if (mainCamera != null)
        {
            Vector3 targetCamPos = initialPosition + (transform.forward * focusDistance) + (Vector3.up * focusHeight);
            mainCamera.position = Vector3.Lerp(mainCamera.position, targetCamPos, cameraMoveSpeed * Time.deltaTime);

            Vector3 lookTarget = initialPosition + (Vector3.up * focusHeight);
            Quaternion targetRot = Quaternion.LookRotation(lookTarget - mainCamera.position);
            mainCamera.rotation = Quaternion.Slerp(mainCamera.rotation, targetRot, cameraMoveSpeed * Time.deltaTime);
        }

        // Advance dialogue on E, Space, or Left Mouse Click
        if (Input.GetKeyDown(advanceKey) || Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            NextLine();
        }
    }

    // Triggers automatically when the Player walks into the Guide's trigger zone
    void OnTriggerEnter(Collider other)
    {
        if (!playWhenPlayerApproaches || isDialogueActive) return;
        if (onlyTriggerOnce && hasTriggered) return;

        if (other.CompareTag("Player"))
        {
            StartDialogue();
        }
    }

    public void StartDialogue()
    {
        if (dialogueLines.Length == 0) return;

        hasTriggered = true;
        currentLineIndex = 0;
        isDialogueActive = true;

        if (dialoguePanel != null) dialoguePanel.SetActive(true);
        if (speakerNameText != null) speakerNameText.text = npcName;
        if (dialogueBodyText != null) dialogueBodyText.text = dialogueLines[currentLineIndex];

        // Freeze player movement and stop walking animation
        if (playerMovementScript != null)
        {
            playerMovementScript.enabled = false;
            Animator playerAnim = playerMovementScript.GetComponentInChildren<Animator>();
            if (playerAnim != null) playerAnim.SetBool("Walk", false);
        }

        if (playerRigidbody != null)
        {
            playerRigidbody.linearVelocity = Vector3.zero;
            playerRigidbody.angularVelocity = Vector3.zero;
        }

        // Pause normal camera follow script so our close-up view takes over
        if (cameraFollowScript != null) cameraFollowScript.enabled = false;
    }

    public void NextLine()
    {
        currentLineIndex++;

        if (currentLineIndex < dialogueLines.Length)
        {
            dialogueBodyText.text = dialogueLines[currentLineIndex];
        }
        else
        {
            EndDialogue();
        }
    }

    void EndDialogue()
    {
        isDialogueActive = false;
        if (dialoguePanel != null) dialoguePanel.SetActive(false);

        // Give movement and camera control back to the player
        if (playerMovementScript != null) playerMovementScript.enabled = true;
        if (cameraFollowScript != null) cameraFollowScript.enabled = true;
    }
}
