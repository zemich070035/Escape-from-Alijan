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

    [SerializeField] public bool MainMenuOptions;

    private void Update()
    {
        //if (Input.GetKeyDown(KeyCode.F))
        //{
        //    graphicsDropdown.captionText.text = "àûûûûû";
        //}
    }

    private void Awake()
    {
        OptionsValuesManager.instance.Options = this;
    }

    private void OnEnable()
    {
        musicVolumeSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat("MusicVolume"));

        sensivitySlider.SetValueWithoutNotify(PlayerPrefs.GetFloat("Sensivity"));

        if (graphicsDropdown)
            graphicsDropdown.captionText.text = OptionsValuesManager.GraphicLevelName;
    }

    private void OnDisable()
    {
        PlayerPrefs.SetFloat("Sensivity", sensivitySlider.value);

        PlayerPrefs.SetFloat("MusicVolume", musicVolumeSlider.value);
    }

    private void OnDestroy()
    {
        PlayerPrefs.SetFloat("Sensivity", sensivitySlider.value);

        PlayerPrefs.SetFloat("MusicVolume", musicVolumeSlider.value);
    }
}
