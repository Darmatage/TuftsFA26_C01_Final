using UnityEngine;
using UnityEngine.SceneManagement;

public class MudHazard : MonoBehaviour
{
    private void OnTriggerEnter(Collider other) => CheckPlayer(other);
    private void OnTriggerStay(Collider other) => CheckPlayer(other);

    private void CheckPlayer(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        // 1. Clear any active jump or speed power-ups on the Player
        PlayerBuffs playerBuffs = other.GetComponent<PlayerBuffs>();
        if (playerBuffs != null)
        {
            playerBuffs.ClearAllBuffs();
        }

        // 2. Respawn all collected buff pickups back in their original spots
        DirectBuffPickup.RespawnAllPickups();

        // 3. Respawn player at checkpoint (or reload scene if no CheckpointManager exists)
        if (CheckpointManager.Instance != null)
        {
            CheckpointManager.Instance.Respawn();
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
