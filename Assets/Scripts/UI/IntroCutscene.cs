using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class IntroCutscene : MonoBehaviour
{
    public Image drawing;
    public TMP_Text currentText;
    public int currentPage;
    public Sprite[] drawings;
    public string[] texts;
    public string nextScene = "BeachLevelScene";

    void Update()
    {
        if (Input.GetButtonDown("Interact"))
        {
            currentPage++;
            if (currentPage >= drawings.Length)
            {
                SceneManager.LoadScene(nextScene);
                currentPage = drawings.Length - 1;
                return;
            }
        }
        drawing.sprite = drawings[currentPage];
        currentText.text = texts[currentPage];
    }
}
