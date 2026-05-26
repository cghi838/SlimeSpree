using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class EnemyDamageOnTouch : MonoBehaviour
{
    public int contactDamage = 1;       // Damage amount to Player
    public float hitCooldown = 1.0f;    // Interval (in seconds) between consecutive shots to the same target(player)
    public LayerMask playerMask; // Player layer
    public float teleportRadius = 4f; // Random offset movementmovement radius
    private float lastHitTime = -999f;
    private Vector2 minOffset = new Vector2(3, 3); // Minimum offset to avoid overlapping with player

    /* void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true; // set trigger is true
    } */

    void Awake()
    {
        var col = GetComponent<Collider2D>();
        col.isTrigger = false;                         // Collider
        var rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (!IsInPlayerMask(other.gameObject)) return;

        TryHit(other.collider);
    }

    void TryHit(Collider2D other)
    {
        // Debug.Log("Enemy try to hit Player");

        // Cooldown time
        if (Time.time - lastHitTime < hitCooldown) return;

        // Apply damage to PlayerHealth
        var ph = other.GetComponent<PlayerHealth>();
        if (ph != null)
        {
            ph.TakeDamage(contactDamage);
            lastHitTime = Time.time;
            // Debug.Log($"Enemy hit Player! - {contactDamage} HP");

            // Teleport to random offset
            TeleportWithOffset();
        }
    }

    // Random teleport offset
    private void TeleportWithOffset()
    {
        // Random offset within a circular range around the current location
        Vector2 offset = Random.insideUnitCircle * teleportRadius;
        transform.position = (Vector2)transform.position + offset + minOffset;

        // Debug.Log("Enemy moved with offset: " + offset + " to New pos: " + transform.position);
    }

    private bool IsInPlayerMask(GameObject obj)
    {
        return (playerMask.value & (1 << obj.layer)) != 0;
    }
}