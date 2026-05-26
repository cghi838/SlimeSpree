using UnityEngine;

public interface ICollectable
{
    // apply item effect, when success return true
    bool Apply(GameObject target, int amount);
}