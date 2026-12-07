using UnityEngine;
using TMPro;

public class textChangerCheckpoint : MonoBehaviour
{
    public TMP_Text text;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            text.text = "Try out the new ability you've learned here!";
        }
    }
}
