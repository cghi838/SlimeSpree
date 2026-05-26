using UnityEngine;

public class RewardDropper : MonoBehaviour
{
    public GameObject coinPrefab;        // Coin item prefab
    public GameObject powerCandyPrefab;  // Power ammo item prefab

    public Vector2Int coinRange = new Vector2Int(2, 5); // Coin 2~5
    [Range(0f, 1f)] public float powerCandyChance = 0.2f; // 20% probability

    public float scatterRadius = 0.5f;   // Scatter

    // Drop reward
    public void DropRewards()
    {
        Vector2 origin = transform.position;

        // Instantiate a number of coin rewards
        int coins = Random.Range(coinRange.x, coinRange.y + 1);
        for (int i = 0; i < coins; i++)
        {
            Vector2 offset = Random.insideUnitCircle * scatterRadius;
            Instantiate(coinPrefab, origin + offset, Quaternion.identity);
        }

        // Instantiate PowerCandy probability drop
        if (powerCandyPrefab && Random.value < powerCandyChance)
        {
            Vector2 offset = Random.insideUnitCircle * scatterRadius;
            Instantiate(powerCandyPrefab, origin + offset, Quaternion.identity);
        }
    }
}
