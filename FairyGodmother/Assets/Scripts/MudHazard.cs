using UnityEngine;
using UnityEngine.SceneManagement;

public class MudHazard : MonoBehaviour
{
    private void OnTriggerEnter(Collider other) => CheckPlayer(other);
    private void OnTriggerStay(Collider other) => CheckPlayer(other);

    private void CheckPlayer(Collider other)
    {
        if (!other.CompareTag("Player")) return;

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
