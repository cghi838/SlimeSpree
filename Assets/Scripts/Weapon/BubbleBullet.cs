using System.Collections;
using UnityEngine;
[RequireComponent(typeof(Collider2D), typeof(Rigidbody2D))]

public class BubbleBullet : MonoBehaviour
{
    public float lifetime = 4f;    // Life time
    public float bindDuration = 2.5f;  // Enemy trap time
    public float liftSpeed = 1.8f;  // Lifting speed
    public LayerMask hurtMask;          // Enemy layer

    Rigidbody2D rb;
    Collider2D col;
    Coroutine lifeCR;                  // Destroy coroutine

    void Awake()
    {
        col = GetComponent<Collider2D>();
        if (col) col.isTrigger = true;

        rb = GetComponent<Rigidbody2D>();
        if (rb)
        {
            rb.gravityScale = 0f;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        }
    }

    void OnEnable()
    {
        if (lifetime > 0f) lifeCR = StartCoroutine(SelfDestructAfter(lifetime));
    }

    IEnumerator SelfDestructAfter(float t)
    {
        yield return new WaitForSeconds(t);
        Destroy(gameObject);
    }

    void Start()
    {
        if (rb) rb.linearVelocity += Vector2.up * 0.5f; // Lifting 
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Layer filter
        if (((1 << other.gameObject.layer) & hurtMask.value) == 0) return;

        // Get BubbleBind from Enemy root
        Transform host = other.attachedRigidbody ? other.attachedRigidbody.transform : other.transform;
        var bind = host.GetComponentInParent<BubbleBind>();
        if (!bind)
        {
            // Debug.LogWarning("[Bubble] Target has no BubbleBind. Please add it to enemy root.");
            return;
        }
        // Apply BubbleBind
        bind.Apply(bindDuration, liftSpeed);

        // Stop coroutine
        if (lifeCR != null) StopCoroutine(lifeCR);

        // Disable projectiles
        if (rb) { rb.linearVelocity = Vector2.zero; rb.simulated = false; }
        if (col) col.enabled = false;

        // Attach to the enemy and float together
        transform.SetParent(bind.transform, worldPositionStays: true);
        transform.localRotation = Quaternion.identity;

        // Remove the bubble object when popped
        bind.OnReleased -= HandleReleased;
        bind.OnReleased += HandleReleased;
    }


    void HandleReleased()
    {
        // Unsubscribe when destroy
        var bind = transform.parent ? transform.parent.GetComponent<BubbleBind>() : null;
        if (bind != null) bind.OnReleased -= HandleReleased;
        Destroy(gameObject);
    }
}
