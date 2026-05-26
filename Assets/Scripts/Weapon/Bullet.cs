using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 12f;
    public float lifetime = 5f;
    public float damage = 4f;
    public LayerMask hurtMask; // enermy layer

    public Transform owner; // dependency injection

    private Rigidbody2D rb;
    private Collider2D col;

    void Awake()
    {
        col = GetComponent<Collider2D>();
        col.isTrigger = true;

        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
    }
    void OnEnable()
    {
        // lifetime apply
        if (lifetime > 0f) Destroy(gameObject, lifetime);
    }

    // External launcher/direction/mask injection if necessary
    public void Fire(Vector2 dir, Transform ownerRef = null, LayerMask? hurt = null)
    {
        if (ownerRef) owner = ownerRef;
        if (hurt.HasValue) hurtMask = hurt.Value;
        rb.linearVelocity = dir.normalized * speed;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Hits only the specified layer. In this case, only enemy and obstacle layer
        //        if (((1 << other.gameObject.layer) & hurtMask.value) != 0) return;
        int layerMask = (1 << LayerMask.NameToLayer("Enemy")) | (1 << LayerMask.NameToLayer("Obstacle"));
        if (((1 << other.gameObject.layer) & layerMask) == 0) return;

        // Debug.Log("bullet on trigger enter");
        var eh = other.GetComponent<EnemyHealth>(); // if other object is enemy, eh would not be null
        if (eh != null)
        {
            // Debug.Log("enermy health");
            eh.TakeDamage(damage);
            Destroy(gameObject); // Hit an enemy and bullet is gone
        }
        else
        {
            Destroy(gameObject); // Hit something else and bullet is gone
        }
    }
}
