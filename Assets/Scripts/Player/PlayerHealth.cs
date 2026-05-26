using System;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public GameObject gameControllerObject;
    public float maxHP = 10f; // max health point
    public static Action<float, float> OnHpChanged; // event
    public Slider healthBar;

    private float health; // current health point
    private GameController gameController; // reference to GameController

    void Awake()
    {
        if (gameControllerObject) gameController = gameControllerObject.GetComponent<GameController>();
    }

    void Start()
    {
        Reset();
    }

    public void TakeDamage(float damageToTake)
    {
        if (health <= 0f) return;                 // If you're already dead, ignore it
        float dmg = Mathf.Max(0f, damageToTake);  // Negative input guard
        health = Mathf.Clamp(health - dmg, 0f, maxHP);
        healthBar.value = health;
        // Debug.Log("Hit! Current HP = " + health);
        if (health <= 0f)
        {
            gameObject.SetActive(false); // Player inactive
            if (gameController) gameController.GameOverYouLose();
        }
        OnHpChanged?.Invoke(health, maxHP); // notify
    }
    public void Heal(float amount)
    {
        health = Mathf.Clamp(health + Mathf.Max(0f, amount), 0f, maxHP);
        healthBar.value = health;
        OnHpChanged?.Invoke(health, maxHP); // notify
    }

    public void Reset()
    {
        health = Mathf.Max(1f, maxHP); // health must be at least 1
        healthBar.value = maxHP;
        OnHpChanged?.Invoke(health, maxHP); // notify when started
    }
}
