using System;
using UnityEngine;

public class WeaponLoadOut : MonoBehaviour
{
    public WeaponSlot[] slots;
    public int activeIndex = 0;
    public event Action<Sprite, int, int> AmmoInfoChanged;  // Active Weapon (displayImage, clip, reserve) UI

    private WeaponSlot[] startingSlots;

    void Awake()
    {
        if (slots != null)
        {
            startingSlots = new WeaponSlot[slots.Length];
            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i] != null)
                {
                    startingSlots[i] = new WeaponSlot();
                    startingSlots[i].sprite = slots[i].sprite;
                    startingSlots[i].bulletPrefab = slots[i].bulletPrefab;
                    startingSlots[i].clipSize = slots[i].clipSize;
                    startingSlots[i].ammoInClip = slots[i].ammoInClip;
                    startingSlots[i].reserveAmmo = slots[i].reserveAmmo;
                    startingSlots[i].unlocked = slots[i].unlocked;
                    startingSlots[i].audioPrefab = slots[i].audioPrefab; // Add audio prefab
                }
            }
        }
        NormalizeActive();
        NotifyAmmo(); 
    }

    // Active Weapon
    public WeaponSlot Active
    {
        get
        {
            return (slots != null && activeIndex >= 0 && activeIndex < slots.Length) ? slots[activeIndex] : null;
        }
    }

    // Switch weapons
    public bool SetActive(int idx)
    {
        if (slots == null || slots.Length == 0) return false;
        if (idx < 0 || idx >= slots.Length) return false;

        var target = slots[idx];
        if (target == null || target.bulletPrefab == null) return false;

        if (!target.unlocked) return false; // Coins/unlocks are externally responsible

        activeIndex = idx;
        NotifyAmmo();

        // Auto reload if magazine is 0 immediately after selection 
        if (Active.ammoInClip <= 0) ReloadActive();
        return true;
    }

    // Select left/right rotation
    public void Cycle(int dir)
    {
        if (slots == null || slots.Length == 0) return;
        int tries = 0, idx = activeIndex;
        do
        {
            idx = (idx + dir + slots.Length) % slots.Length;
            tries++;
            var s = slots[idx];
            if (s != null && s.bulletPrefab != null)
            {
                if (SetActive(idx)) return;
            }
        } while (tries <= slots.Length);
    }

    public bool CanFireCurrent()
    {
        return Active != null && Active.IsUsable() && Active.ammoInClip > 0;
    }

    // UseAmmo consumes 1 bullet
    public bool ConsumeOneActive()
    {
        if (Active == null || !Active.IsUsable()) return false;
        if (!Active.ConsumeOne()) return false;
        NotifyAmmo();
        return true;
    }

    // Reload (reserve to ammo)
    public bool ReloadActive()
    {
        if (Active == null || !Active.IsUsable()) return false;

        bool ok = Active.TryReload();
        if (!ok && Active.reserveAmmo <= 0)
        {
            Debug.Log("No reserve ammo!");
        }

        if (ok) NotifyAmmo();
        return ok;
    }

    // AddReserveAmmo
    public void AddReserveAmmoActive(int amount)
    {
        if (Active == null || !Active.IsUsable()) return;
        if (amount <= 0) return;

        Active.AddReserveAmmo(amount);
        // Debug.Log($"[W{activeIndex + 1}] Reserve ammo +{amount} �� {Active.reserveAmmo}");
        NotifyAmmo();
    }

    // AddToClip
    public void AddToClipActive(int amount)
    {
        if (Active == null || !Active.IsUsable()) return;
        if (amount <= 0) return;

        Active.AddToClip(amount);
        NotifyAmmo();
    }

    public void Reset()
    {
        if (startingSlots == null) return ;
        slots = new WeaponSlot[startingSlots.Length];
        for (int i = 0; i < startingSlots.Length; i++)
        {
            if (startingSlots[i] != null)
            {
                slots[i] = new WeaponSlot();
                slots[i].sprite = startingSlots[i].sprite;
                slots[i].bulletPrefab = startingSlots[i].bulletPrefab;
                slots[i].clipSize = startingSlots[i].clipSize;
                slots[i].ammoInClip = startingSlots[i].ammoInClip;
                slots[i].reserveAmmo = startingSlots[i].reserveAmmo;
                slots[i].unlocked = startingSlots[i].unlocked;
                slots[i].audioPrefab = startingSlots[i].audioPrefab; // Add audio prefab
            }
        }
        NotifyAmmo();
    }


    public void NormalizeActive()
    {
        if (slots == null || slots.Length == 0) { activeIndex = -1; return; }
        activeIndex = Mathf.Clamp(activeIndex, 0, slots.Length - 1);
        var cur = slots[activeIndex];
        if (cur == null || cur.bulletPrefab == null || !cur.unlocked)
        {
            for (int i = 0; i < slots.Length; i++)
            {
                var s = slots[i];
                if (s != null && s.bulletPrefab != null && s.unlocked)
                { activeIndex = i; break; }
            }
        }
    }

    public void NotifyAmmo()
    {
        var s = Active;
        Sprite sprite = (s != null) ? s.sprite : null;
        // Debug.Log($"{sprite}");
        int clip = (s != null && s.IsUsable()) ? s.ammoInClip : 0;
        int res = (s != null && s.IsUsable()) ? s.reserveAmmo : 0;
        AmmoInfoChanged?.Invoke(sprite, clip, res);
    }
}
