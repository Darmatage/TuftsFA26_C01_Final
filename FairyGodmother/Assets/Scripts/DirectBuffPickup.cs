using System.Collections.Generic;
using UnityEngine;

public class DirectBuffPickup : MonoBehaviour
{
    public BuffType buffType = BuffType.Jump;
    public float multiplier = 1.6f;
    public float duration = 15f;
    public float spinSpeed = 60f;

    // Tracks all buff pickups in the level so they can respawn when the player dies
    private static List<DirectBuffPickup> allPickups = new List<DirectBuffPickup>();

    void Awake()
    {
        if (!allPickups.Contains(this))
        {
            allPickups.Add(this);
        }
    }

    void OnDestroy()
    {
        allPickups.Remove(this);
    }

    void Update()
    {
        transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.World);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerBuffs buffs = other.GetComponent<PlayerBuffs>();
            if (buffs != null)
            {
                buffs.Apply(buffType, multiplier, duration);
                // Hide instead of Destroy so it can respawn in the exact same spot!
                gameObject.SetActive(false);
            }
        }
    }

    // Call this whenever the player dies/respawns!
    public static void RespawnAllPickups()
    {
        allPickups.RemoveAll(p => p == null);
        foreach (DirectBuffPickup pickup in allPickups)
        {
            pickup.gameObject.SetActive(true);
        }
    }
}
