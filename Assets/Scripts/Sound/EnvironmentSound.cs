using System.Collections;
using UnityEngine;

public class EnvironmentSound : MonoBehaviour
{
    public AudioClip[] ambientSounds; // Array of different wind sounds for variation
    public float ambientVolume = 0.35f;
    public Vector2 ambientChangeIntervalRange = new Vector2(10f, 30f); // Random interval range (in seconds) between wind sound changes
    private AudioSource ambientAudioSource;

    void Start()
    {
        // Ambient sounds
        ambientAudioSource = gameObject.AddComponent<AudioSource>();
        ambientAudioSource.loop = true; // Always loop the current sound
        ambientAudioSource.spatialBlend = 0.5f; // Blend between 2D and 3D
        ambientAudioSource.volume = ambientVolume;
        if (ambientSounds.Length > 0)
        {
            StartCoroutine(PlayRandomAmbientSound());
        }
    }

    private IEnumerator PlayRandomAmbientSound()
    {
        while (true)
        {
            // Play a random ambient sound
            AudioClip randomSound = ambientSounds[Random.Range(0, ambientSounds.Length)];
            ambientAudioSource.clip = randomSound;
            ambientAudioSource.Play();

            // Wait for a random interval before switching
            float interval = Random.Range(ambientChangeIntervalRange.x, ambientChangeIntervalRange.y);
            yield return new WaitForSeconds(interval);
        }
    }
}
