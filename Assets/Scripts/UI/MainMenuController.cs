using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public Slider diffSlider;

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
        diffSlider.value = PlayerPrefs.GetInt("Difficulty", 1);
        diffSlider.onValueChanged.AddListener(SetDifficulty);
    }
    public void SetDifficulty(float value)
    {
        PlayerPrefs.SetInt("Difficulty", (int)value);
        PlayerPrefs.Save();
    }
}
