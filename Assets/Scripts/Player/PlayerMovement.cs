using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public GameObject gameControllerObject;
    public float speed = 4f; // Top-down 2D move (XY) 
    // Mud  - Slow down
    [Range(0.2f, 2f)] public float speedMultiplier = 1f; // modify by Mud Stickiness

    // Soda Fountain (trigger) - Jump 
    public float gravityDuringJump = 3f;    // Gravity during the jump
    public float landingEpsilon = 0.02f;    // Landing snap tolerance
    [Range(0f, 1f)] public float airControl = 0.0f; // Air control (0 = none, 1 = same as ground)
    public Animator animator;

    private Rigidbody2D rb;
    private Vector2 move;   // input (-1..1) XY movement
    private bool isJumping = false;
    private float baselineY;                // Floor height at the start of the jump
    private GameController gameController; // reference to GameController
    
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        // Top-down 2D Game
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        if (gameControllerObject) gameController = gameControllerObject.GetComponent<GameController>();
    }

    void Update()
    {
        // GameController
        if (gameController == null || !gameController.IsRunning()) return;

        // WASD-Key/ LeftRightUpDown-ArrayKey
        move = InputSystem.actions["Move"].ReadValue<Vector2>();
        //Debug.Log("move.magnitude=" + move.magnitude);
        if (move.magnitude > 1e-4f)
        {
            animator.SetBool("Move", true);
        }
        else
        {
            animator.SetBool("Move", false);
        }
        // Landing without collider Landing when falling and reaching a reference height
        if (isJumping && rb.linearVelocity.y <= 0f && transform.position.y <= baselineY + landingEpsilon)
        {
            Land();
        }
    }

    private void FixedUpdate()
    {
        if (gameController == null || !gameController.IsRunning()) return;

        // Apply velocity after diagonal normalization
        Vector2 dir = move.sqrMagnitude > 1e-4f ? move.normalized : Vector2.zero;
        //rb.linearVelocity = dir * speed;
        //animator.SetBool("Walk", dir.magnitude > 1e-4f);
        // Jumping or not        
        if (!isJumping)
        {
            // Top-down XY movement
            rb.linearVelocity = new Vector2(dir.x * speed * speedMultiplier,
                                      dir.y * speed * speedMultiplier);
        }
        else
        {
            // Jumping: X controls, Y is left to gravity/impulse
            float targetX = dir.x * speed * speedMultiplier;
            float newTargetX = Mathf.Lerp(rb.linearVelocity.x, targetX, airControl); // airControl=0�̸� ����
            rb.linearVelocity = new Vector2(newTargetX, rb.linearVelocity.y);
        }

        // Flip the sprite depending on the left/right direction using scale factor
        if (Mathf.Abs(rb.linearVelocity.x) > 0.001f)
        //sr.flipX = rb.linearVelocity.x < 0f;
        {
            // new sign
            float sign = rb.linearVelocity.x < 0f ? -1f : 1f;
            // player renderer flip
            var s = transform.localScale;
            s.x = Mathf.Abs(s.x) * sign;
            transform.localScale = s;
        }
    }

    private void Land()
    {
        isJumping = false;
        rb.gravityScale = 0f;

        // Snap to floor height + vertical velocity cleanup
        Vector3 p = transform.position;
        p.y = baselineY;
        transform.position = p;

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
    }

    // Launch jump to start from Soda Fountain
    public void ExternalLaunch(Vector2 v0, float gravity = -1f)
    {
        baselineY = transform.position.y;
        isJumping = true;
        rb.gravityScale = gravity > 0f ? gravity : gravityDuringJump;

        // After reset, apply parabolic starting speed
        rb.linearVelocity = v0;
    }

    public bool IsJumping()
    {
        return isJumping;
    }

    public void SetSpeedMultiplier(float multiplier)
    {
        speedMultiplier = multiplier;
    }
}
