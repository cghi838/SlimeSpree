using UnityEngine;
using UnityEngine.InputSystem;

public class ShopUIController : MonoBehaviour
{
    public GameObject shopPanel;   // Canvas > ShopPanel
    public PlayerShoot playerShoot; // Disable when opened
    public bool pauseTime = true;  // If true, timeScale=0 when opened

    // Only open when in proximity
    public bool requireInZone = false;
    public bool isPlayerInZone = true; // If requireInZone=false, it always behaves as if true

    void Start()
    {
        if (shopPanel) shopPanel.SetActive(false);
        if (!playerShoot) playerShoot = FindFirstObjectByType<PlayerShoot>();
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        if (kb.eKey.wasPressedThisFrame && (!requireInZone || isPlayerInZone))
            Toggle(true);

        if (shopPanel && shopPanel.activeSelf && kb.escapeKey.wasPressedThisFrame)
            Toggle(false);
    }

    public void Toggle(bool open)
    {
        if (shopPanel) shopPanel.SetActive(open);
        if (playerShoot) playerShoot.enabled = !open;

        if (pauseTime) Time.timeScale = open ? 0f : 1f;

        Cursor.lockState = open ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = open;
    }
}
