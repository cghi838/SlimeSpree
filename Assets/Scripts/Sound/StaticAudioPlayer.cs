using UnityEngine;

public class StaticAudioPlayer : MonoBehaviour
{
    // make a singleton
    public static StaticAudioPlayer Instance { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    public void PlaySound(AudioSource soundPrefab)
    {
        AudioSource sound = Instantiate<AudioSource>(soundPrefab);
        if (sound)
        {
            sound.Play();
            Destroy(sound.gameObject, sound.clip.length + 0.1f); // destroy .1 second later after playing
        }
    }
}
