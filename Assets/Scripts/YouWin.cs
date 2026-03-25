using UnityEngine;
using TMPro;

public class YouWin : MonoBehaviour

{
    public GameObject winTextObject;
    public AudioClip winSound;

    private bool yaGano = false;

    public void Ganar()
{
    Debug.Log("GANÉ");

    if (yaGano) return;
    yaGano = true;

    winTextObject.SetActive(true);
    winTextObject.GetComponent<TextMeshProUGUI>().text = "You Win!";

    MusicaFondo.instance.DetenerMusica();

    AudioSource.PlayClipAtPoint(winSound, transform.position);

    Time.timeScale = 0f;
}

    
}
