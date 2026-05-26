using System;
using System.Collections.Generic;
using UnityEngine;

public class BubbleBind : MonoBehaviour
{
    public float floatSpeed = 1.8f; // Rising speed
    public event Action OnReleased; // Bubble release notification event

    // Movement scripts that will stop movement while the bubble is still active
    public Behaviour[] disableWhileBound;

    // For restoring the original state
    float remain;
    Rigidbody2D rb;
    RigidbodyType2D origType;
    RigidbodyConstraints2D origCons;
    float origGravity;
    bool captured;            // capture physics state

    // Track only targets to revive
    readonly List<Behaviour> disabledList = new List<Behaviour>(16);

    // Apply bubbles (update duration/speed)
    public void Apply(float duration, float lift)
    {
        remain = Mathf.Max(remain, duration);
        floatSpeed = Mathf.Max(floatSpeed, lift);

        if (!captured)
        {
            // Enemy (Rigidbody2D)
            rb = GetComponent<Rigidbody2D>();
            if (!rb) rb = GetComponentInParent<Rigidbody2D>();

            if (rb != null)
            {
                // Store the original rb values
                origType = rb.bodyType;
                origCons = rb.constraints;
                origGravity = rb.gravityScale;

                // Minimize external movement interference: Kinematic + MovePosition
                rb.bodyType = RigidbodyType2D.Kinematic;
                rb.gravityScale = 0f;
                rb.linearVelocity = Vector2.zero;
                rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            }
            captured = true;

            DisableMovementBehaviours();
        }
    }

    void DisableMovementBehaviours()
    {
        // Temporarily disable the specified scripts
        disabledList.Clear();
        if (disableWhileBound != null)
        {
            foreach (var b in disableWhileBound)
            {
                if (b && b.enabled)
                {
                    b.enabled = false;
                    disabledList.Add(b);
                }
            }
        }
    }

    void FixedUpdate()
    {
        if (remain > 0f)
        {
            remain -= Time.fixedDeltaTime;

            if (rb != null)
                rb.MovePosition(rb.position + Vector2.up * (floatSpeed * Time.fixedDeltaTime));
            else
                transform.position += Vector3.up * (floatSpeed * Time.fixedDeltaTime); // RB 없을 때 대체

            return;
        }
        Release();
    }

    void Release()
    {
        // Restore the original state
        if (rb != null)
        {
            rb.bodyType = origType;
            rb.gravityScale = origGravity;
            rb.constraints = origCons;
        }

        // Restore the disabled script
        for (int i = 0; i < disabledList.Count; i++)
            if (disabledList[i]) disabledList[i].enabled = true;
        disabledList.Clear();

        captured = false;
        remain = 0f;

        OnReleased?.Invoke(); // notify
    }
}
