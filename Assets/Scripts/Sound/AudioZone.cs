using UnityEngine;
using UnityEngine.Audio;

public class AudioZone : MonoBehaviour
{
    public AudioMixerSnapshot[] snapshotsToTransitionTo;
    public float transitionTime = 1.0f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("AudioZone: OnTriggerEnter2D with " + collision.name);
        foreach (AudioMixerSnapshot snapshot in snapshotsToTransitionTo)
        {
            snapshot.TransitionTo(transitionTime);
        }
    }
}