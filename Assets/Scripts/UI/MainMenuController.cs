using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public Slider diffSlider;
    public GameObject superModeButton;

    public void LoadSuperScene(string sceneToLoad)
    {
        PlayerPrefs.SetInt("SuperMode", 1);
        SceneManager.LoadScene(sceneToLoad);
    }
    public void LoadScene(string sceneToLoad)
    {
        SceneManager.LoadScene(sceneToLoad);
    }
    void Start()
    {
        Time.timeScale = 1;
        if (PlayerPrefs.GetInt("GameCompleted") >= 1) superModeButton.SetActive(true);
        else superModeButton.SetActive(false);
        diffSlider.value = PlayerPrefs.GetInt("Difficulty", 1);
        diffSlider.onValueChanged.AddListener(SetDifficulty);
    }
    public void SetDifficulty(float value)
    {
        PlayerPrefs.SetInt("Difficulty", (int)value);
        PlayerPrefs.Save();
    }
}
