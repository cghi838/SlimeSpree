using UnityEngine;

public class ButtonClickSound : MonoBehaviour
{
    public AudioSource buttonClickSoundPrefab;

    public void OnButtonClick()
    {
        StaticAudioPlayer.Instance.PlaySound(buttonClickSoundPrefab);
    }
}