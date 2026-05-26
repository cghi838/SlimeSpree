using UnityEngine;

public class ShopTerminal : MonoBehaviour
{
    [Header("Catalog")]
    public ShopProduct[] products;

    [Header("Assign in Inspector")]
    public PlayerInventory playerInventory;  // Player coin
    public PlayerHealth playerHealth;     // Player health
    public WeaponLoadOut weaponLoadOut;    // Player weapon

    // Call by passing index from UGUI button
    public void PurchaseByIndex(int index)
    {
        if (products == null || index < 0 || index >= products.Length) return;
        Purchase(products[index]);
    }

    public bool Purchase(ShopProduct product)
    {
        if (product == null) return false;
        if (playerInventory == null)
        {
            Debug.LogWarning("[Shop] PlayerInventory missing.");
            return false;
        }

        // Coin spend
        if (!playerInventory.TrySpend(product.cost))
        {
            Debug.Log("[Shop] Not enough Candy Coins.");
            return false;
        }

        // Apply effect 
        bool applied = ApplyEffect(product);
        if (!applied)
        {
            // Roll back
            playerInventory.AddCoins(product.cost);
            Debug.LogWarning("[Shop] Purchase failed. Refunded.");
            return false;
        }

        Debug.Log($"[Shop] Purchased: {product.displayName} (cost {product.cost})");
        return true;
    }

    private bool ApplyEffect(ShopProduct product)
    {
        switch (product.type)
        {
            case ShopProductType.UnlockWeaponSlot:
                return ApplyUnlockWeapon(product.slotIndex);

            case ShopProductType.AmmoPackActive:
                return ApplyAmmoPackActive(product.amount);

            case ShopProductType.AddToClipActive:
                return ApplyAddToClipActive(product.amount);

            case ShopProductType.Heal:
                return ApplyHeal(product.amount);

            default:
                return false;
        }
    }

    private bool ApplyUnlockWeapon(int slotIndex)
    {
        if (weaponLoadOut == null || weaponLoadOut.slots == null) return false;
        if (slotIndex < 0 || slotIndex >= weaponLoadOut.slots.Length) return false;

        var slot = weaponLoadOut.slots[slotIndex];
        if (slot == null || slot.bulletPrefab == null)
        {
            Debug.LogWarning("[Shop] Target slot has no bullet prefab.");
            return false;
        }

        if (slot.unlocked)
        {
            Debug.Log("[Shop] Already unlocked.");
            return false;
        }

        // Unlock
        slot.unlocked = true;

        Debug.Log($"[Shop] Unlocked weapon slot #{slotIndex + 1}");
        weaponLoadOut.NotifyAmmo();
        return true;
    }

    // when ShopProductType.AmmoPackActive
    private bool ApplyAmmoPackActive(int amount)
    {
        if (weaponLoadOut == null || amount <= 0) return false;
        if (weaponLoadOut.Active == null || !weaponLoadOut.Active.IsUsable()) return false;

        weaponLoadOut.AddReserveAmmoActive(amount);
        return true;
    }

    private bool ApplyAddToClipActive(int amount)
    {
        if (weaponLoadOut == null || amount <= 0) return false;
        if (weaponLoadOut.Active == null || !weaponLoadOut.Active.IsUsable()) return false;

        weaponLoadOut.AddToClipActive(amount);
        return true;
    }

    private bool ApplyHeal(int amount)
    {
        if (playerHealth == null || amount <= 0) return false;
        playerHealth.Heal(amount);
        return true;
    }
}

