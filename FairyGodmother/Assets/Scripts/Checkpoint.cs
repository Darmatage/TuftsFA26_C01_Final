using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Collider))]
public class Checkpoint : MonoBehaviour
{
    [SerializeField] private Transform spawnPoint;

    public ParticleSystem reachedVfx;

    [Header("Blink")]
     private GameObject blinkTarget;      // visual to blink; falls back to this object
     private float blinkInterval = 0.3f;  // seconds on/off
     private float blinkDuration = 5f;    // 0 = blink forever

    //public AudioSource reachedSound;

    private bool activated;

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"[Checkpoint] '{name}' ENTERED by '{other.name}' (tag: {other.tag})", this);
        if (activated || !other.CompareTag("Player")) return;

        activated = true;

        Transform point = spawnPoint != null ? spawnPoint : transform;
        CheckpointManager.Instance.SetCheckpoint(point.position, point.rotation);

        if (reachedVfx != null)
        {
            Instantiate(reachedVfx, transform.position, transform.rotation);
        }
        //if (reachedSound != null) reachedSound.Play();

        StartCoroutine(Blink());
    }

    private IEnumerator Blink()
    {
        GameObject target = blinkTarget != null ? blinkTarget : gameObject;
        Renderer[] renderers = target.GetComponentsInChildren<Renderer>();

        float elapsed = 0f;
        bool visible = true;

        while (blinkDuration <= 0f || elapsed < blinkDuration)
        {
            visible = !visible;
            foreach (var r in renderers) r.enabled = visible;

            yield return new WaitForSeconds(blinkInterval);
            elapsed += blinkInterval;
        }

        // always end visible
        foreach (var r in renderers) r.enabled = true;
    }
}
