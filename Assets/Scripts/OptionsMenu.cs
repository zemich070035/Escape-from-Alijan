using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using UnityEngine.InputSystem;

public class OptionsMenu : MonoBehaviour
{
    private OptionsValuesManager options;

    [SerializeField] public Slider musicVolumeSlider;
    [SerializeField] public Slider sensivitySlider;

    private void Update()
    {
        //if (Input.GetKeyDown(KeyCode.F))
        //{
        //    musicVolumeSlider.SetValueWithoutNotify(musicVolumeSlider.minValue / 4);

        //    OptionsValuesManager.instance.ChangeMusicVolume();
        //}

        //Debug.Log(musicVolumeSlider.value);
    }

    private void OnEnable()
    {
        options = OptionsValuesManager.instance;
        
        options.Options = this;

        musicVolumeSlider.SetValueWithoutNotify(OptionsValuesManager.instance.MusicVolume);
        sensivitySlider.SetValueWithoutNotify(OptionsValuesManager.instance.CameraSensivity);
    }
}
