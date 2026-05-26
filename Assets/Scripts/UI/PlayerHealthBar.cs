using UnityEngine;
// I followed this blog post to create a health bar above the player character.
// https://velog.io/@mkang0818/Unity-2D-HpBar%EC%B2%B4%EB%A0%A5%EB%B0%94-Slider
// Then, I did a lot of trial and error to make it work properly.
public class PlayerHealthBar : MonoBehaviour
{
    public GameObject player;

    private Vector3 offset = new Vector3(0, 3f, 0);

    void Update()
    {
        transform.position = player.transform.position + offset;
    }
}
