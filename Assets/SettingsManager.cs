using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsManager : MonoBehaviour
{
    [Header("Panel")]
    public GameObject settingsPanel;

    [Header("Music")]
    public Slider musicSlider;

    void Start()
    {
        if (MusicManager.Instance != null)
            musicSlider.value = MusicManager.Instance.GetVolume();

        musicSlider.onValueChanged.AddListener(OnMusicSliderChanged);
    }

    public void OpenSettings()
    {
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
    }

    void OnMusicSliderChanged(float value)
    {
        if (MusicManager.Instance != null)
            MusicManager.Instance.SetVolume(value);
    }
}
