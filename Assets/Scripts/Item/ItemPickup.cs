using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class ItemPickup : MonoBehaviour
{
    public MonoBehaviour collectableBehaviour; // Use ICollectable MonoBehavior
    public int amount = 1;
    public LayerMask playerMask;          // Player layer

    private ICollectable collectable; // Reference to ICollectable

    void Awake()
    {
        // If collectableBehaviour implements ICollectable, get an interface reference, otherwise return null
        collectable = collectableBehaviour as ICollectable;
        if (collectable == null) Debug.LogError($"{name} collectableBehaviour must have ICollectable");
    }

    void Reset()
    {
        // Set to trigger automatically
        GetComponent<Collider2D>().isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (collectable == null) return;
        if (!IsInPlayerMask(other.gameObject)) return; // Check other is Player

        bool success = collectable.Apply(other.gameObject, amount); // Apply effect when obtaining an item
        if (success)
        {
            Destroy(gameObject); // Simply destroy item
        }
    }

    private bool IsInPlayerMask(GameObject obj)
    {
        return (playerMask.value & (1 << obj.layer)) != 0;
    }
}

