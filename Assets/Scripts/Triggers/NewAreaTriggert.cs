using UnityEngine;
using TMPro;

public class NewAreaTrigger : MonoBehaviour
{
    public Animator newAreaTextAnim;
    public TMP_Text newAreaText;
    public string areaName;
    public Color newTint, newTint2;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            GameController gc = GameController.gameController;
            newAreaTextAnim.SetTrigger("ShowUp");
            newAreaText.text = areaName;
            gc.currentSong++;
            gc.StartCoroutine(gc.SetNewTint(newTint, newTint2));
            Destroy(gameObject);
        }
    }
}
