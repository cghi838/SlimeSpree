using UnityEngine;

public class PowerAmmoCollectable : MonoBehaviour, ICollectable
{
    // Apply item effect 
    public bool Apply(GameObject target, int amount)
    {
        var weaponLoadOut = target.GetComponent<WeaponLoadOut>();
        if (!weaponLoadOut) return false;
        // Add amount to clip active on weapon loadout
        weaponLoadOut.AddToClipActive(amount);

        return true;
    }
}
