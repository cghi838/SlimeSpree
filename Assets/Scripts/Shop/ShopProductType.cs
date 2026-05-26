public enum ShopProductType
{
    UnlockWeaponSlot,     // Unlocks a specific weapon slot (slotIndex)
    AmmoPackActive,       // Adds reserve ammo to the active weapon (+amount)
    AddToClipActive,      // Adds ammo to clip of the active weapon (+amount) (<clipSize)
    Heal                  // Restore player's health (+amount)
}
