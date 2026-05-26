using System.Collections.Generic;
using UnityEngine;

// This class creates non-moving game objects 
class SlimeSpreeGameObjectCreator : MonoBehaviour
{
    // Creates number of game objects using the given prefab and adds them to the list
    public void Create(List<SlimeSpreeGameObject> list, GameObject prefab, int numOfPrefabs, int minX, int minY, int maxX, int maxY, bool ammo = false)
    {
        //float sizeX = 3f, sizeY = 3f; // set enough size to cover the bounding area of an item
        for (int i = 0; i < numOfPrefabs; i++)
        {
            GameObject obj = Instantiate(prefab, Vector3.zero, Quaternion.identity);
            float sizeX, sizeY;
            Collider2D collider = obj.GetComponent<Collider2D>();
            if (collider == null)
            {
                sizeX = obj.transform.localScale.x;
                sizeY = obj.transform.localScale.y;
            }
            else
            {
                sizeX = collider.bounds.size.x / 2;
                sizeY = collider.bounds.size.y / 2;
            }
            float x, y;
            // If the point (x, y) is located within the area of any prefab object in the list, regenerate x and y.
            do
            {
                // create not too close to the border            
                x = Random.Range(minX + sizeX, maxX - sizeX);
                y = Random.Range(minY + sizeY, maxY - sizeY);
            } while (IsOverlapping(list, x, y, sizeX, sizeY));
            if (ammo) print("x = " + x + ", y = " + y);
            Vector3 spawnPos = new Vector3(x, y, 0);
            obj.transform.position = spawnPos;
            list.Add(new SlimeSpreeGameObject(obj, spawnPos.x - sizeX, spawnPos.y - sizeY, spawnPos.x + sizeX, spawnPos.y + sizeY));
        }
    }

    bool IsOverlapping(List<SlimeSpreeGameObject> list, float x, float y, float sizeX, float sizeY)
    {
        foreach (SlimeSpreeGameObject obj in list)
        {
            // if one of the corner point is in prefab'area, then return true
            if (obj.IsInBoundary(x - sizeX, y - sizeY) || obj.IsInBoundary(x - sizeX, y + sizeY) ||
                obj.IsInBoundary(x + sizeX, y - sizeY) || obj.IsInBoundary(x + sizeX, y + sizeY))
            {
                // Debug.Log("area conflict occurred");
                return true;
            }
        }
        return false;
    }
}