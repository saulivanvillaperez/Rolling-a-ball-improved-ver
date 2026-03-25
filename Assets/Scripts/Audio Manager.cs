using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    public AudioClip coinSound;

    void Awake()
    {
        instance = this;
    }

    public void PlayCoinSound(Vector3 position)
    {
        AudioSource.PlayClipAtPoint(coinSound, position);
    }
}