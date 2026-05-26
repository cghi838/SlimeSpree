using UnityEngine;

public class ChocolateWall : AbstractObstacle
{
    public float maxHP = 3;                 // durability
    public ParticleSystem breakPSPrefab;  // Particle System Prefab

    private float health;
    private RewardDropper dropper; // reward dropper
    private Animator animator;
    private bool isAnimationStarted = false;
    private float animationStartTime = 0f;
    private float animationDuration = 1.1f;

    protected override void Awake()
    {
        base.Awake();    // GetComponent<Collider2D>().isTrigger = false;
        health = maxHP; // chocolate wall health        
        dropper = GetComponent<RewardDropper>(); // reward dropper
        animator = GetComponent<Animator>();
    }

    // isTrigger=false since the ChocolateWall should be blocked by a collider 
    protected override bool ShouldBeTrigger()
    {
        return false;
    }

    void Update()
    {
        if (isAnimationStarted && animator != null)
        {
            // Assuming the animation length is 0.5 seconds, adjust as necessary
            if (Time.time - animationStartTime >= animationDuration)
            {
                animator.SetBool("Hit", false);
                isAnimationStarted = false;
                Destroy(gameObject); // Destroy after animation
            }
        }
    }

    public void TakeDamage(float dmg)
    {
        if (health <= 0) return;

        health -= dmg;
        // Debug.Log($"Chocolate Wall took {dmg} damage    HP {health}/{maxHP}");

        if (health <= 0) Break();
    }

    private void Break()
    {
        // Particle Effect 
        if (breakPSPrefab)
        {
            Instantiate(breakPSPrefab, transform.position, Quaternion.identity);
        }

        // Reward Dropper to display a coin or power candy
        if (dropper) dropper.DropRewards();
        animator.SetBool("Hit", true);
        isAnimationStarted = true;
        animationStartTime = Time.time;
        // Simply destroy
        //Destroy(gameObject);
    }
}
