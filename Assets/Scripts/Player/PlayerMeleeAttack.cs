using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMeleeAttack : MonoBehaviour
{
    public int damage = 1;                  // Damage to walls
    public float attackRange = 1.0f;        // Attack distance
    public float attackCooldown = 0.5f;     // Cooldown time
    public LayerMask wallMask;              // Obstacle layer (where ChocolateWall belongs to)
    public GameObject gameControllerObject;
    public Animator animator;
    public AudioSource hitSoundPrefab;

    private GameController gameController;
    private float lastAttackTime;

    void Awake()
    {
        if (gameControllerObject) gameController = gameControllerObject.GetComponent<GameController>();
    }

    void Update()
    {
        // GameController
        if (gameController == null || !gameController.IsRunning()) return;

        // C-key
        if (InputSystem.actions["Crouch"].WasPressedThisFrame())
        {
            animator.SetBool("Hit", true);
            TryMeleeAttack();
        }
        else
        {
            animator.SetBool("Hit", false);
        }
    }

    void TryMeleeAttack()
    {
        if (Time.time - lastAttackTime < attackCooldown) return;
        lastAttackTime = Time.time;

        // The direction viewed from the player's position
        Vector2 facingDir = transform.localScale.x >= 0 ? Vector2.right : Vector2.left;

        // Detecting attack range with raycast
        RaycastHit2D hit = Physics2D.Raycast(transform.position, facingDir, attackRange, wallMask);

        if (hit.collider != null)
        {
            ChocolateWall wall = hit.collider.GetComponent<ChocolateWall>();
            if (wall != null)
            {
                StaticAudioPlayer.Instance.PlaySound(hitSoundPrefab); // Add hit sound
                wall.TakeDamage(damage);
                // Debug.Log("Hit Chocolate Wall with melee!");
            }
        }

        // Debug Ray
        //Debug.DrawRay(transform.position, facingDir * attackRange, Color.red, 0.2f);
    }
}
