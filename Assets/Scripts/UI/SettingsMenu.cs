using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SettingsMenu : MonoBehaviour
{
    public Slider volumeSlider;
    public Toggle vsyncToggle;

    void Start()
    {
        volumeSlider.value = PlayerPrefs.GetFloat("MasterVolume", 1f);
        AudioListener.volume = PlayerPrefs.GetFloat("MasterVolume", 1f);
        volumeSlider.onValueChanged.AddListener(SetVolume);
        bool isVSyncOn = PlayerPrefs.GetInt("VSync", 1) == 1;
        QualitySettings.vSyncCount = PlayerPrefs.GetInt("VSync", 1);
        vsyncToggle.isOn = isVSyncOn;
        vsyncToggle.onValueChanged.AddListener(SetVSync);
    }
    public void SetVolume(float newVolume)
    {
        AudioListener.volume = newVolume;
        PlayerPrefs.SetFloat("MasterVolume", newVolume);
        PlayerPrefs.Save();
    }
    public void SetVSync(bool isOn)
    {
        QualitySettings.vSyncCount = isOn ? 1 : 0;
        PlayerPrefs.SetInt("VSync", isOn ? 1 : 0);
        PlayerPrefs.Save();
    }
    public void LoadScene(string sceneToLoad)
    {
        SceneManager.LoadScene(sceneToLoad);
    }
}
