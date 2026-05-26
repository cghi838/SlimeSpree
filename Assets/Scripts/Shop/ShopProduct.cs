using System;
using UnityEngine;

[Serializable]
public class ShopProduct
{
    [Header("Identity")]
    public string productId = "shop_item_001";
    public string displayName = "Ammo Pack +6";

    [Header("Pricing")]
    [Min(0)] public int cost = 5;     // pricing of coin

    [Header("Effect")]
    public ShopProductType type = ShopProductType.AmmoPackActive;
    public int amount = 6;            // number of reserve ammo gained, the amount of health restored
    public int slotIndex = 0;         // index for UnlockWeaponSlot (ShopProductType.UnlockWeaponSlot)
}
