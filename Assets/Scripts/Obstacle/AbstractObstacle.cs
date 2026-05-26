using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public abstract class AbstractObstacle : MonoBehaviour
{
    // Use [SerializeField] to expose it to the Inspector, and use protected to restrict internal use
    [SerializeField]
    protected LayerMask targetMask; // ChocolateWall and SodaFountain (Player layer), StickyMudZone (Player and Enemy layer)
    protected Collider2D ObstacleCollider { get; private set; } // Obstacle collider

    protected virtual void Awake()
    {
        ObstacleCollider = GetComponent<Collider2D>();
        ObstacleCollider.isTrigger = ShouldBeTrigger(); // Use ShouldBeTrigger abstract method
    }

    // Force child classes to define the Collider's isTrigger
    protected abstract bool ShouldBeTrigger();

    // Check if it's in targetMask layer
    protected bool IsTargetInMask(GameObject obj)
    {
        return (targetMask.value & (1 << obj.layer)) != 0;
    }
}

