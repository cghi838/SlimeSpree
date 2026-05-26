using System;
using UnityEngine;

[Serializable]
public class WeaponSlot
{
    public string displayName = "Ammo"; // Prefab display name
    public GameObject bulletPrefab;  // Bullet prefab (Rigidbody2D + Bullet Included)
    public float bulletSpeed = 10f; // Bullet speed

    public int clipSize = 6;     // Max ammo
    public int ammoInClip = 6;   // Current ammo
    public int reserveAmmo = 18; // Reserve ammo
    public bool unlocked = true;   // If false it is locked
    public Sprite sprite;
    public AudioSource audioPrefab;  // Fire sound

    public bool IsUsable()
    {
        return bulletPrefab != null && unlocked;
    }

    // UseAmmo
    public bool ConsumeOne()
    {
        if (ammoInClip <= 0) return false;
        ammoInClip--;
        return true;
    }

    // Reload
    public bool TryReload()
    {
        if (ammoInClip >= clipSize) return false;
        if (reserveAmmo <= 0) return false;

        int need = clipSize - ammoInClip;
        int take = Mathf.Min(need, reserveAmmo);
        ammoInClip += take;
        reserveAmmo -= take;
        return take > 0;
    }

    // AddToClip
    public void AddToClip(int amount)
    {
        if (amount <= 0) return;
        ammoInClip = Mathf.Min(clipSize, ammoInClip + amount);
    }

    // AddReserveAmmo
    public void AddReserveAmmo(int amount)
    {
        if (amount <= 0) return;
        // reserveAmmo = Mathf.Min(maxReserve, reserveAmmo + amount);
        reserveAmmo += amount;
    }
}
