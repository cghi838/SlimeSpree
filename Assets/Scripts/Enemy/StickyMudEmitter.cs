using UnityEngine;

public class StickyMudEmitter : MonoBehaviour
{
    public GameObject mudZonePrefab;          // StickyMudZone prefab
    [Range(0f, 100f)] public float chancePercent = 10f; // Spawn probability
    public float checkInterval = 3.0f;          // Try once every few seconds
    public Vector2 spawnOffset = Vector2.zero;  // Position offset

    float timer;

    void Update()
    {
        if (!mudZonePrefab) return;

        timer += Time.deltaTime;
        if (timer < checkInterval) return;
        timer = 0f;

        // Instantiate MudZone probability drop
        if (Random.value < chancePercent * 0.01f)
        {
            Instantiate(mudZonePrefab, (Vector2)transform.position + spawnOffset, Quaternion.identity);
        }
    }
}
