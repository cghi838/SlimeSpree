using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public GameController gameController;
    public Transform target; // Chase target = player
    public float moveSpeed = 2.5f; // Movement speed
    public float sightRadius = 6f; // Radius to recognize players
    public float stopDistance = 0.75f; // Distance to stop when too close (to avoid overlap)

    [Range(0.2f, 2f)] public float speedMultiplier = 1f; // Mud slowdown 

    public Animator animator;
    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        // Top-down 2D Game
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
    }

    private void FixedUpdate()
    {
        if (gameController == null || !gameController.IsRunning()) return;
        
        if (target == null)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 toTarget = (Vector2)(target.position - transform.position);
        float dist = toTarget.magnitude;

        // Stop if out of sight or too close
        if (dist > sightRadius || dist <= stopDistance)
        {
            rb.linearVelocity = Vector2.zero;
        }
        else
        {
            // Or tracking
            Vector2 dir = toTarget / dist; // Normalized
            rb.linearVelocity = dir * moveSpeed * speedMultiplier;

            // Flip the sprite depending on the left/right direction using scale factor
            if (Mathf.Abs(rb.linearVelocity.x) > 0.001f)
            {
                // New sign
                float sign = rb.linearVelocity.x < 0f ? -1f : 1f;
                // Renderer flip using scale x reflection
                var s = transform.localScale;
                s.x = Mathf.Abs(s.x) * sign;
                transform.localScale = s;
            }
        }

        // Set animator
        if (animator != null)
        {
            if (rb.linearVelocity.magnitude > 1e-4f)
            {
                animator.SetBool("Move", true);
            }
            else
            {
                animator.SetBool("Move", false);
            }
        }

    }

    // Set speed multiplier
    public void SetSpeedMultiplier(float multiplier)
    {
        speedMultiplier = multiplier;
    }
}
