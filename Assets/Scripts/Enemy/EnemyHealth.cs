using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public GameController gameController;
    public float maxHP = 10f; // Max health point
    public AudioSource hitSoundPrefab; // Hit sound effect
    public AudioSource dieSoundPrefab; // Die sound effect
    public ParticleSystem diePSPrefab;  // Particle System Prefab

    private float health; // Current health point
    private RewardDropper dropper; // Reward dropper

    void Awake()
    {
        Reset();
        dropper = GetComponent<RewardDropper>(); // Reward dropper
    }

    public void TakeDamage(float damageToTake)
    {
        if (health <= 0f) return;                 // If you're already dead, ignore it
        StaticAudioPlayer.Instance.PlaySound(hitSoundPrefab);
        float dmg = Mathf.Max(0f, damageToTake);  // Negative input guard
        health = Mathf.Clamp(health - dmg, 0f, maxHP);
        // Debug.Log("Hit! Current HP = " + health);
        if (health <= 0f) Die();
    }

    public void Reset()
    {
        health = Mathf.Max(1f, maxHP);
    }

    private void Die()
    {
        // Particle Effect 
        if (diePSPrefab)
        {
            Instantiate(diePSPrefab, transform.position, Quaternion.identity);
        }
        if (dropper) dropper.DropRewards();
        if (gameController) gameController.DestroyEnemy(gameObject);
        StaticAudioPlayer.Instance.PlaySound(dieSoundPrefab);
        Destroy(gameObject); // Simply destroy

    }
}
