using UnityEngine;

public class SongTrigger : MonoBehaviour
{
    public AudioClip newSong;
    public bool useTransitions = true;

    void OnTriggerEnter2D(Collider2D other)
    {
        GameController gc = GameController.gameController;
        if (other.tag == "Player")
        {
            gc.aud.clip = newSong;
            gc.aud.Play();
        }
    }
}
