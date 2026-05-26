using System;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public int coins = 0; // coin
    public static Action<int> OnCoinsChanged; // UIManager event
    public static int CurrentCoins { get; private set; } // CurrentCoins

    void Awake()
    {
        CurrentCoins = coins;
    }

    public bool TrySpend(int amount)
    {
        if (amount <= 0) return true;
        if (coins < amount) return false;
        coins -= amount;
        CurrentCoins = coins;
        // Debug.Log("TrySpend Coins " + amount + " coin(s)!");
        OnCoinsChanged?.Invoke(coins);
        return true;
    }

    public void AddCoins(int amount)
    {
        coins += amount;
        CurrentCoins = coins;
        // Debug.Log("AddCoins " + amount + " coin(s)!");
        OnCoinsChanged?.Invoke(coins); // notify
    }

    public void Reset()
    {
        coins = 0;
        OnCoinsChanged?.Invoke(coins); // notify
    }
}


