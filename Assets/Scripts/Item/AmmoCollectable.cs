using UnityEngine;

public class AmmoCollectable : MonoBehaviour, ICollectable
{
    // Apply item effect 
    public bool Apply(GameObject target, int amount)
    {
        var weaponLoadOut = target.GetComponent<WeaponLoadOut>();
        if (!weaponLoadOut) return false;

        // Add amount to reserve ammo active on weapon loadout
        weaponLoadOut.AddReserveAmmoActive(amount);

        return true;
    }
}