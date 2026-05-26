using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Manages and updates all main UI elements (HP, Coins, Ammo, Time) 
public class UIManager : MonoBehaviour
{
    // public TextMeshProUGUI hpText; // health point
    public TextMeshProUGUI coinText; // coin
    public TextMeshProUGUI ammoText; // ammo (candy)
    public TextMeshProUGUI timeText; // time
    public Slider timeSlider;
    public Image ammoImage;

    private void OnEnable()
    {
        PlayerInventory.OnCoinsChanged += UpdateCoinUI;
        PlayerShoot.OnAmmoInfoChanged += UpdateAmmoInfoUI;
        GameController.OnTimeChanged += UpdateTimeUI;
    }

    private void OnDisable()
    {
        PlayerInventory.OnCoinsChanged -= UpdateCoinUI;
        PlayerShoot.OnAmmoInfoChanged -= UpdateAmmoInfoUI;
        GameController.OnTimeChanged -= UpdateTimeUI;
    }

    // Update the Coin count text
    private void UpdateCoinUI(int coins)
    {
        if (coinText != null) coinText.text = $"{coins}";
    }
            
    // Update the Ammo text (name, ammoInClip, reserveAmmo)
    private void UpdateAmmoInfoUI(Sprite sprite, int ammoInClip, int reserveAmmo)
    {
        ammoImage.sprite = sprite;
        if (ammoText != null) ammoText.text = $"{ammoInClip}/{reserveAmmo}";
    }

    // Update the Time counter text
    private void UpdateTimeUI(int time)
    {
        // if (timeText != null) timeText.text = $"Time: {time}";
        if (timeSlider != null) timeSlider.value = time;
    }
}
