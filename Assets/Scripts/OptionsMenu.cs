using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

public class OptionsMenu : MonoBehaviour
{
    private OptionsValuesManager options;

    [SerializeField] public Slider musicVolumeSlider;
    [SerializeField] public Slider sensivitySlider;

    private void OnEnable()
    {
        options = OptionsValuesManager.instance;
        
        options.Options = this;

        //musicVolumeSlider.onValueChanged.AddListener(options.ChangeMusicVolume);
    }
}
