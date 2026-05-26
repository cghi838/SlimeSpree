using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Collider2D))]
public class ShopKioskZone : MonoBehaviour
{
    public GameObject shopPanel;   // Canvas > ShopPanel (Set inactive)
    public bool openOnEnter = false;
    public bool requirePressE = true;
    public bool pauseTime = true;

    public PlayerShoot playerShoot; // playerShoot set to be inactive

    private bool inZone;
    private bool isOpen;

    void Reset()
    {
        var c = GetComponent<Collider2D>();
        c.isTrigger = true;
    }

    void Start()
    {
        if (shopPanel != null) shopPanel.SetActive(false);
        
    }
    void Update()
    {
        if (!inZone) return;
        if (!requirePressE) return;

        var kb = Keyboard.current;
        if (kb != null && kb.eKey.wasPressedThisFrame) Open(true);
        if (isOpen && kb != null && kb.escapeKey.wasPressedThisFrame) Open(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsPlayer(other)) return;
        inZone = true;
        if (openOnEnter) Open(true);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!IsPlayer(other)) return;
        inZone = false;
        if (openOnEnter || isOpen) Open(false);
    }

    bool IsPlayer(Collider2D other)
    {
        return other.GetComponent<PlayerInventory>() != null;
    }

    void Open(bool open)
    {
        isOpen = open;
        if (shopPanel != null) shopPanel.SetActive(open);
        if (playerShoot != null) playerShoot.enabled = !open;
        if (pauseTime) Time.timeScale = open ? 0f : 1f;

        Cursor.lockState = open ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = open;
    }
}
