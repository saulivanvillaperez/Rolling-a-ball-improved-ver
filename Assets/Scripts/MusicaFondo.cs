using UnityEngine;

public class MusicaFondo : MonoBehaviour
{
    public AudioSource audioSource;

    public AudioClip[] canciones;

    private int indiceActual = 0;

    private bool juegoTerminado = false;

    public static MusicaFondo instance;

    void Awake()
    {
        instance = this;
    }

    void Start()
{
    indiceActual = Random.Range(0, canciones.Length);
    ReproducirCancion();
}

    void Update()
    {
    if (!audioSource.isPlaying && !juegoTerminado)
    {
        SiguienteCancion();
    }
    }

    void ReproducirCancion()
    {
        audioSource.clip = canciones[indiceActual];
        audioSource.Play();
    }

    void SiguienteCancion()
    {
        indiceActual++;

        if (indiceActual >= canciones.Length)
        {
            indiceActual = 0; // vuelve al inicio
        }

        ReproducirCancion();
    }

    public void DetenerMusica()
{
    juegoTerminado = true;
    audioSource.Stop();
}
}