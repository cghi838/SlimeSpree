using UnityEngine;
using System.Collections.Generic;

class EnemyManager : MonoBehaviour
{
    public GameObject gameControllerObject;

    private List<GameObject> enemies;
    private GameController gameController;

    void Awake()
    {
        enemies = new List<GameObject>();
        if (gameControllerObject) gameController = gameControllerObject.GetComponent<GameController>();
    }

    // Spawn a number of enemies
    public void Create(int numOfEnemies, GameObject prefab, GameObject player, int minX, int minY, int maxX, int maxY)
    {
        for (int i = 0; i < numOfEnemies; i++)
        {
            Vector3 spawnPos = new Vector3(Random.Range(minX, maxX), Random.Range(minY, maxY), 0);
            // Debug.Log("Spawn Enemy at " + spawnPos);
            GameObject enemy = Instantiate(prefab, spawnPos, Quaternion.identity);
            enemy.GetComponent<EnemyMovement>().target = player.transform;
            enemy.GetComponent<EnemyMovement>().gameController = gameController;
            enemy.GetComponent<EnemyHealth>().gameController = gameController;
            enemies.Add(enemy);
        }
    }

    public void DestroyEnemy(GameObject enemy)
    {
        if (enemies.Contains(enemy))
        {
            enemies.Remove(enemy);
        }
    }

    public int GetCount()
    {
        return enemies.Count;
    }

    public void Reset()
    {
        for (int i = 0; i < enemies.Count; i++)
        {
            Destroy(enemies[i]);
        }
        enemies.Clear();
    }
}