using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class OptionsMenu : MonoBehaviour
{
    [SerializeField] public Slider musicVolumeSlider;
    [SerializeField] public Slider sensivitySlider;
    [SerializeField] public TMP_Dropdown graphicsDropdown;
    [SerializeField] public TextMeshProUGUI GraphicsCaptionText;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            OptionsValuesManager.instance.ChangeMusicVolume();
        }

        //Debug.Log(OptionsValuesManager.GraphicLevel);
        //Debug.Log(OptionsValuesManager.GraphicLevelName);
        //Debug.Log(PlayerPrefs.GetInt("GraphicLevel"));
    }

    private void OnEnable()
    {
        musicVolumeSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat("MusicVolume"));

        sensivitySlider.SetValueWithoutNotify(PlayerPrefs.GetFloat("Sensivity"));

        if (graphicsDropdown)
            GraphicsCaptionText.text = OptionsValuesManager.GraphicLevelName;
    }

    private void SaveSettings()
    {
        PlayerPrefs.SetFloat("Sensivity", sensivitySlider.value);

        PlayerPrefs.SetFloat("MusicVolume", musicVolumeSlider.value);
    }
    
    private void OnDisable()
    {
        SaveSettings();
    }
}
