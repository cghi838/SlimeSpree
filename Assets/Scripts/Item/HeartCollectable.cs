using UnityEngine;

public class HeartCollectable : MonoBehaviour, ICollectable
{
    // Apply item effect 
    public bool Apply(GameObject target, int amount)
    {
        var playerHealth = target.GetComponent<PlayerHealth>();
        if (playerHealth == null) return false;

        // Add amount to heal player health
        // Debug.Log($"Healed by {amount} using Heart Gummy.");
        playerHealth.Heal(amount);

        return true;
    }
}