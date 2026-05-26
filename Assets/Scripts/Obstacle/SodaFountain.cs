using UnityEngine;


public class SodaFountain : AbstractObstacle
{
    public float launchSpeed = 12f;        // Departure speed magnitude
    [Range(5f, 85f)] public float launchAngleDeg = 60f; // Angle (degrees) relative to the ground (X-axis)
    public float gravityDuringJump = 3f;    // Gravity during jumping
    public float bounceCooldown = 0.35f;

    protected override void Awake()
    {
        base.Awake();    // GetComponent<Collider2D>().isTrigger = true;
    }

    // SodaFountain collder isTrigger=true  
    protected override bool ShouldBeTrigger()
    {
        return true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsTargetInMask(other.gameObject)) return;

        var mover = other.GetComponent<PlayerMovement>();
        var rb = other.attachedRigidbody;
        if (mover == null || rb == null) return;

        // Parabolic jump logic
        #region Generated_Code_by_ChatGPT

        // Calculate launch direction
        Vector2 xDir = Vector2.right; // Default: +X
        Vector2 away = (other.transform.position - transform.position);
        xDir = away.x >= 0f ? Vector2.right : Vector2.left; // In the top-down model, only X is used for horizontal

        // Generate initial velocity v0 with angle/velocity
        float rad = launchAngleDeg * Mathf.Deg2Rad;
        float vx = launchSpeed * Mathf.Cos(rad) * Mathf.Sign(xDir.x);
        float vy = launchSpeed * Mathf.Sin(rad);
        Vector2 v0 = new Vector2(vx, vy);

        // Parabolic departure
        mover.ExternalLaunch(v0, gravityDuringJump);
        #endregion
    }
}
