using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuSettings : MonoBehaviour
{
    public GameObject settingsPanel;
    public Slider volumeSlider;
    public TMP_Text volumeLabel;

    private const string VolumeKey = "MasterVolume";

    private void Start()
    {
        float savedVolume = Mathf.Clamp01(
            PlayerPrefs.GetFloat(VolumeKey, 1f)
        );

        if (volumeSlider != null)
        {
            volumeSlider.minValue = 0f;
            volumeSlider.maxValue = 1f;
            volumeSlider.wholeNumbers = false;

            volumeSlider.SetValueWithoutNotify(savedVolume);
            volumeSlider.onValueChanged.AddListener(SetVolume);
        }

        SetVolume(savedVolume);

        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }
    }

    public void OpenSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
        }
        else
        {
            Debug.LogError("Не подключён Settings Panel.");
        }
    }

    public void CloseSettings()
    {
        PlayerPrefs.Save();

        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }
    }

    public void SetVolume(float value)
    {
        value = Mathf.Clamp01(value);

        AudioListener.volume = value;
        PlayerPrefs.SetFloat(VolumeKey, value);

        if (volumeLabel != null)
        {
            int percent = Mathf.RoundToInt(value * 100f);
            volumeLabel.text = $"Громкость: {percent}%";
        }
    }

    public void QuitGame()
    {
        PlayerPrefs.Save();
        Debug.Log("Выход из игры. В редакторе Unity Play нужно остановить вручную.");
        Application.Quit();
    }

    private void OnDestroy()
    {
        if (volumeSlider != null)
        {
            volumeSlider.onValueChanged.RemoveListener(SetVolume);
        }
    }
}