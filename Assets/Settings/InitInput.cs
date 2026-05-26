using UnityEngine;
using UnityEngine.InputSystem;

public class InitInput : MonoBehaviour {
  [RuntimeInitializeOnLoadMethod] static void InitGlobalInputActions() => InputSystem.actions.Enable();
}
