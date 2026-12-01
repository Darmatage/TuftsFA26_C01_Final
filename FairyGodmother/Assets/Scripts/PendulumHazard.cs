using UnityEngine;

public class PendulumHazard : MonoBehaviour
{
    [Header("Hit Behavior")]
    public bool killPlayerOnHit = false;   // Check if hitting the block respawns the player like the mud
    public float knockbackForce = 18f;     // How hard it shoves the player backward/sideways
    public float upwardKnockback = 6f;     // Slight pop into the air so they don't snag on the floor

    private void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;

        if (killPlayerOnHit)
        {
            // Clear buffs & respawn at checkpoint (same as your MudHazard!)
            PlayerBuffs buffs = collision.gameObject.GetComponent<PlayerBuffs>();
            if (buffs != null) buffs.ClearAllBuffs();

            DirectBuffPickup.RespawnAllPickups();

            if (CheckpointManager.Instance != null)
            {
                CheckpointManager.Instance.Respawn();
            }
        }
        else
        {
            // Knock the player backward off the bridge / away from the block
            Rigidbody playerRb = collision.gameObject.GetComponent<Rigidbody>();
            if (playerRb != null)
            {
                Vector3 pushDir = (collision.transform.position - transform.position).normalized;
                pushDir.y = 0f;
                playerRb.linearVelocity = Vector3.zero;
                playerRb.AddForce((pushDir * knockbackForce) + (Vector3.up * upwardKnockback), ForceMode.Impulse);
            }
        }
    }
}
