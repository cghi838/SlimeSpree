using UnityEngine;
using UnityEngine.Audio;

public class SodaFountainAreaAudioZone : MonoBehaviour
{
    public AudioMixerSnapshot[] snapshotsToTransitionTo;
    public float transitionTime = 1.0f;

    private bool isStarting;

    void Start()
    {
        isStarting = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        snapshotsToTransitionTo[0].TransitionTo(transitionTime);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        snapshotsToTransitionTo[1].TransitionTo(transitionTime);
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (isStarting)
        {
            snapshotsToTransitionTo[0].TransitionTo(transitionTime);
            isStarting = false;
        }
    }
}
