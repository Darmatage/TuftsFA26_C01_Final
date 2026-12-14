using UnityEngine;
using System.Collections.Generic;

public class PlayerBuffs : MonoBehaviour
{
    class ActiveBuff
    {
        public BuffType type;
        public float multiplier;
        public float remaining;
    }

    readonly List<ActiveBuff> active = new List<ActiveBuff>();
 
    public float SpeedMultiplier { get; private set; } = 1f;
    public float JumpMultiplier { get; private set; } = 1f;

    [SerializeField] private PlayerPickup messages;

    void Awake()
    {
        if (messages == null)
            messages = GetComponent<PlayerPickup>();
    }
 
    //duration <= 0 means permanent
    public void Apply(BuffType type, float multiplier, float duration)
    {
        active.Add(new ActiveBuff
        {
            type = type,
            multiplier = multiplier,
            remaining = duration > 0f ? duration : float.PositiveInfinity
        });
        Recalculate();

        if (messages != null)
            messages.ShowMessage(GetStartMessage(type, duration));
    }

    string GetStartMessage(BuffType type, float duration)
    {
        string time = duration > 0f ? " for " + Mathf.CeilToInt(duration) + "s" : "";

        switch (type)
        {
            case BuffType.Speed: return "Speed boost!" + time;
            case BuffType.Jump:  return "Super jump!" + time;
            default:             return type + " buff!" + time;
        }
    }


    // Update is called once per frame
    void Update()
    {
        if (active.Count == 0) return;

        bool changed = false;
        var expired = new List<BuffType>();

        for (int i = active.Count - 1; i >= 0; i--)
        {
            active[i].remaining -= Time.deltaTime;
            if (active[i].remaining <= 0f)
            {
                expired.Add(active[i].type);
                active.RemoveAt(i);
                changed = true;
            }
        }

        if (changed)
        {
            Recalculate();

            // only announce if no other buff of that type is still running
            foreach (var t in expired)
            {
                if (messages != null && GetRemaining(t) <= 0f)
                    messages.ShowMessage(GetEndMessage(t));
            }
        }
    }

    string GetEndMessage(BuffType type)
    {
        switch (type)
        {
            case BuffType.Speed: return "Speed boost wore off.";
            case BuffType.Jump:  return "Super jump wore off.";
            default:             return type + " buff ended.";
        }
    }

    void Recalculate()
    {
        float speed = 1f;
        float jump = 1f;
        foreach (var b in active)
        {
            if (b.type == BuffType.Speed) speed = Mathf.Max(speed, b.multiplier);
            else if (b.type == BuffType.Jump) jump = Mathf.Max(jump, b.multiplier);
        }
        SpeedMultiplier = speed;
        JumpMultiplier = jump;
    }
    public void ClearAllBuffs()
    {
        active.Clear();
        SpeedMultiplier = 1f;
        JumpMultiplier = 1f;
        Debug.Log("All buffs cleared on death!");
    }

    public float GetRemaining(BuffType type)
    {
        float best = 0f;
        foreach (var b in active)
            if (b.type == type && b.remaining > best) best = b.remaining;
        return best;
    }

}
