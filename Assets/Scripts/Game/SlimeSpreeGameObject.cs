using System;
using UnityEngine;

[Serializable]
public class SlimeSpreeGameObject
{
    public GameObject gameObject { get; set; }
    private float minX, minY, maxX, maxY;

    public SlimeSpreeGameObject(GameObject gameObject, float minX, float minY, float maxX, float maxY)
    {
        this.gameObject = gameObject;
        this.minX = minX;
        this.minY = minY;
        this.maxX = maxX;
        this.maxY = maxY;
    }

    public bool IsInBoundary(float x, float y)
    {
        // Debug.Log($"x = {x}, y = {y}, minX = {minX}, minY = {minY}, maxX = {maxX}, maxY = {maxY}");
        return (x >= minX && x <= maxX && y >= minY && y <= maxY);
    }
}