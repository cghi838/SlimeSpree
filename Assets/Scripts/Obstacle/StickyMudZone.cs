using System.Collections.Generic;
using UnityEngine;

public class StickyMudZone : AbstractObstacle
{
    [Range(0.2f, 1f)] public float slowMultiplier = 0.5f;
    private Dictionary<Collider2D, int> inside = new(); // Check if the Collider is already in dictionary

    protected override void Awake()
    {
        base.Awake();    // GetComponent<Collider2D>().isTrigger = true;
    }

    // StickyMudZone collder isTrigger=true  
    protected override bool ShouldBeTrigger()
    {
        return true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Both player & enemy layer
        if (!IsTargetInMask(other.gameObject)) return;

        // When player/enemy first enter mud zone (not re-enter), slow down
        inside[other] = (inside.ContainsKey(other) ? inside[other] : 0) + 1;
        if (inside[other] == 1)
        {
            Apply(other, slowMultiplier);
            // Debug.Log("Player/Enemy entered mud to speed down");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        // Both player & enemy layer
        if (!IsTargetInMask(other.gameObject) || !inside.ContainsKey(other)) return;

        // When player/enemy exit mud zone, back to normal speed
        if (--inside[other] <= 0)
        {
            inside.Remove(other);
            // Debug.Log("Player/Enemy left mud to speed restored");
            Apply(other, 1f); // Back to normal speed
        }
    }

    private void Apply(Collider2D other, float multiplier)
    {
        var pm = other.GetComponentInParent<PlayerMovement>();
        if (pm)
        {
            pm.SetSpeedMultiplier(multiplier);
            return;
        }
        var em = other.GetComponentInParent<EnemyMovement>();
        if (em)
        {
            em.SetSpeedMultiplier(multiplier);
            return;
        }
    }
}
