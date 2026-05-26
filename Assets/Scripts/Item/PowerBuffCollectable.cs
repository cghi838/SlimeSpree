using UnityEngine;

public class PowerBuffCollectable : MonoBehaviour, ICollectable
{
    // Apply item effect 
    public bool Apply(GameObject target, int amount)
    {
        var playerShoot = target.GetComponent<PlayerShoot>();
        if (!playerShoot) return false;
        // Add amount to increase damage power of player shoot
        //playerShoot.AddDamageMultiplier(amount);

        return true;
    }
}