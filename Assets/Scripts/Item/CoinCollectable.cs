using UnityEngine;

public class CoinCollectable : MonoBehaviour, ICollectable
{
    // Apply item effect 
    public bool Apply(GameObject target, int amount)
    {
        var playerInventory = target.GetComponent<PlayerInventory>();
        if (playerInventory == null) return false;
        // Add amount of coin in player inventory
        playerInventory.AddCoins(Mathf.Max(1, amount));

        return true;
    }
}