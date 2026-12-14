using UnityEngine;
using TMPro;
using System.Collections;


public class PlayerPickup : MonoBehaviour
{
    [SerializeField] private GameInventory inventory;
    [SerializeField] private AudioSource pickupSound;

    [Header("Pickup Message")]
    [SerializeField] private GameObject messagePanel;
    [SerializeField] private TMP_Text messageText;     
    [SerializeField] private float messageDuration = 2f;

    Coroutine messageRoutine;

    void Awake()
    {
        if (inventory == null)
            inventory = FindFirstObjectByType<GameInventory>();

        // if (messageText != null)
        //     messageText.gameObject.SetActive(false);

        if (messagePanel != null)
            messagePanel.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("PickUp")) return;

        var pickup = other.GetComponent<ItemPickup>();
        if (pickup == null) return;

        if (inventory.AddItem(pickup.itemId, pickup.amount))
        {
            if (pickupSound != null) pickupSound.Play();
            ShowMessage(pickup.itemId + " has been added to the inventory");
            Destroy(other.gameObject);
        }
    }

    public void ShowMessage(string message)
    {
        if (messagePanel == null || messageText == null) return;

        //if another pickup message is still showing, restart the timer
        if (messageRoutine != null) StopCoroutine(messageRoutine);
        messageRoutine = StartCoroutine(MessageRoutine(message));
    }

    IEnumerator MessageRoutine(string message)
    {
        messageText.text = message;
        messageText.gameObject.SetActive(true);
        messagePanel.SetActive(true);

        yield return new WaitForSeconds(messageDuration);

        messagePanel.SetActive(false);
        messageRoutine = null;
    }
}
