using System;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.UI.Image;

public class PlayerShoot : MonoBehaviour
{
    public WeaponLoadOut loadout;
    public Transform bulletSpawnPoint;       // Bullet spawn point
    public float bulletSpeed = 10f;
    public LayerMask enemyMask; // enemy layer
    public GameObject gameControllerObject;
    public static event Action<Sprite, int, int> OnAmmoInfoChanged; // UI Event: (Display name, Ammo in clip, Reserve Ammo)

    private GameController gameController;

    void Awake()
    {
        if (!loadout) loadout = GetComponent<WeaponLoadOut>();
        if (gameControllerObject) gameController = gameControllerObject.GetComponent<GameController>();
    }

    void OnEnable()
    {
        if (loadout != null) loadout.AmmoInfoChanged += ForwardAmmoInfoChanged;
    }

    void OnDisable()
    {
        if (loadout != null) loadout.AmmoInfoChanged -= ForwardAmmoInfoChanged;
    }

    void Start()
    {
        if (loadout) loadout.NotifyAmmo();
    } 

    // Update is called once per frame
    void Update()
    {
        // GameController
        if (gameController == null || !gameController.IsRunning()) return;

        // Enter-key
        if (InputSystem.actions["Attack"].WasPressedThisFrame()) Shoot();

        // Switch number keys (1-4)
        var kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.digit1Key.wasPressedThisFrame) loadout?.SetActive(0);
            if (kb.digit2Key.wasPressedThisFrame) loadout?.SetActive(1);
            if (kb.digit3Key.wasPressedThisFrame) loadout?.SetActive(2);
            if (kb.digit4Key.wasPressedThisFrame) loadout?.SetActive(3);

            // R-key: Reload
            if (kb.rKey.wasPressedThisFrame) loadout?.ReloadActive();
        }
    }

    public void Shoot()
    {
        if (loadout == null) return;
        var slot = loadout.Active;
        if (slot == null || !slot.IsUsable()) return;

        if (slot.ammoInClip <= 0)
        {
            loadout.ReloadActive();
            return;
        }

        // Ammo Decrease
        if (!loadout.ConsumeOneActive()) return;

        // bullet spawn point origin & direction
        Vector2 origin = bulletSpawnPoint ? (Vector2)bulletSpawnPoint.position : (Vector2)transform.position;
        //Vector2 dir = Vector2.right;
        // use localScale.x: +X(x>=0), -X(x<0)
        float facingSign = transform.localScale.x >= 0f ? 1f : -1f;
        Vector2 dir = new Vector2(facingSign, 0f);
        var rot = Quaternion.FromToRotation(Vector3.right, (Vector3)dir);
        // instantiate bulletPrefab gameObject and fire
        var go = Instantiate(slot.bulletPrefab, origin, rot);
        var rb = go.GetComponent<Rigidbody2D>();
        if (rb) rb.linearVelocity = dir * slot.bulletSpeed;

        // Bullet
        Bullet bullet = go.GetComponent<Bullet>();
        if (bullet != null)
        {
            if (slot.audioPrefab == null) Debug.LogWarning("No audio prefab assigned to the weapon slot.");
            if (StaticAudioPlayer.Instance == null) Debug.LogWarning("No StaticAudioPlayer instance found in the scene.");
            StaticAudioPlayer.Instance.PlaySound(slot.audioPrefab);
            bullet.owner = this.transform; // dependency injection
            bullet.Fire(dir, transform, enemyMask);
        }
    }

    private void ForwardAmmoInfoChanged(Sprite sprite, int clip, int reserve)
    {
        OnAmmoInfoChanged?.Invoke(sprite, clip, reserve); // Notify
    }
}
