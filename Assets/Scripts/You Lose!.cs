using UnityEngine;

public class Enemigo : MonoBehaviour
{
    public AudioClip hitSound;

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            AudioSource.PlayClipAtPoint(
                hitSound,
                transform.position
            );
        }
    }

    
}
