using UnityEngine;

public class HealthCollectable : MonoBehaviour, ICollectable
{
    public Transform player; // chase target = player
    public float sightRadius = 15f; // Radius to recognize players
    public float stopDistance = 0.75f; // Distance to stop when too close (to avoid overlap)
    public Animator animator;

    private void FixedUpdate()
    {
        if (player == null) return;

        Vector2 toTarget = (Vector2)(player.position - transform.position);
        float dist = toTarget.magnitude;

        // Stop heart puming animation if out of sight or too close
        if (dist > sightRadius || dist <= stopDistance)
        {
            animator.SetBool("ComeClose", false);
        }
        else
        {
            animator.SetBool("ComeClose", true);
        }
    }

    // Apply item effect 
    public bool Apply(GameObject target, int amount)
    {
        var playerHealth = target.GetComponent<PlayerHealth>();
        if (playerHealth == null) return false;
        // Add amount to heal player health
        playerHealth.Heal(amount);

        return true;
    }
}
