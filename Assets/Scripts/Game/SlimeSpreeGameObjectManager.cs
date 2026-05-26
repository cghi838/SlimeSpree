using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UIElements;

class SlimeSpreeGameObjectManager : MonoBehaviour
{
    // object prefabls that will be used in all stages
    public GameObject coinItemPrefab;
    public GameObject heartItemPrefab;
    public GameObject ammoItemPrefab;
    public GameObject chocolateWallPrefab;
    public GameObject sodaFountainPrefab;
    public GameObject mudZonePrefab;
    public GameObject sodaFountainArea;

    private SlimeSpreeGameObjectCreator gameObjectCreator;
    private List<SlimeSpreeGameObject> gameObjects;

    void Awake()
    {
        gameObjects = new List<SlimeSpreeGameObject>();
        gameObjectCreator = GetComponent<SlimeSpreeGameObjectCreator>();
    }

    public void Create(int minXOfMap, int minYOfMap, int maxXOfMap, int maxYOfMap,
                       int numOfCoinItems, int numOfHeartItems, int numOfAmmoItems,
                       int numOfChocolateWalls, int numOfSodaFountains)
    {
        // Debug.Log("create gamePrefabs");
        gameObjectCreator.Create(gameObjects, coinItemPrefab, numOfCoinItems, minXOfMap, minYOfMap, maxXOfMap, maxYOfMap);
        gameObjectCreator.Create(gameObjects, heartItemPrefab, numOfHeartItems, minXOfMap, minYOfMap, maxXOfMap, maxYOfMap);
        gameObjectCreator.Create(gameObjects, ammoItemPrefab, numOfAmmoItems, minXOfMap, minYOfMap, maxXOfMap, maxYOfMap);
        gameObjectCreator.Create(gameObjects, chocolateWallPrefab, numOfChocolateWalls, minXOfMap, minYOfMap, maxXOfMap, maxYOfMap);
        // fountain area should not be too close to the right edge(woods area) to make the sound snapshot transition work better
        gameObjectCreator.Create(gameObjects, sodaFountainPrefab, numOfSodaFountains, minXOfMap, minYOfMap, maxXOfMap - 5, maxYOfMap);
        SlimeSpreeGameObject slimeSpreeGameObject = gameObjects[gameObjects.Count - 1];
        if (slimeSpreeGameObject != null)
        {
            GameObject sodaFountain = slimeSpreeGameObject.gameObject;
            Vector2 size = sodaFountain.GetComponent<BoxCollider2D>().size;
            if (sodaFountainArea != null)
            {
                sodaFountainArea.transform.position = sodaFountain.transform.position;
                sodaFountainArea.GetComponent<BoxCollider2D>().size = new Vector2(size.x + 6, size.y + 4);
            }
            else
                Debug.Log("sodaFountainArea is not assigned");
        }
    }

    public void Reset()
    {
        for (int i = 0; i < gameObjects.Count; i++)
        {
            Destroy(gameObjects[i].gameObject);
        }
        gameObjects.Clear();
    }
}
