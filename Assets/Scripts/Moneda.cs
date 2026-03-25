using UnityEngine;

public class Moneda : MonoBehaviour
{
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponentInParent<AudioSource>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            AudioSource.PlayClipAtPoint(
                audioSource.clip,
                transform.position
            );

            Destroy(gameObject);
        }
    }
}