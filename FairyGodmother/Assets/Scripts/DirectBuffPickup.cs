using UnityEngine;

public class DirectBuffPickup : MonoBehaviour
{
    public BuffType buffType = BuffType.Jump;
    public float multiplier = 1.6f;
    public float duration = 15f;
    public float spinSpeed = 60f;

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
                Destroy(gameObject);
            }
            else
            {
                Debug.LogWarning("Player does not have the PlayerBuffs script attached!");
            }
        }
    }
}
