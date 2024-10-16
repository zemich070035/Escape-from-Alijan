using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public enum GraphicLevels { High, Normal, Low }

public class OptionsValuesManager : MonoBehaviour
{
    public static GraphicLevels GraphicLevel = GraphicLevels.Low;
    
    public float CameraSensivity => sensivitySlider.value;
    
    [SerializeField] private AudioMixer _masterMixer;
    private static AudioMixer masterMixer;

    [SerializeField] private AudioSource _m_Source;
    private static AudioSource m_Source;
    
    [SerializeField] public Slider musicVolumeSlider;
    [SerializeField] public Slider sensivitySlider;
    
    public static OptionsValuesManager instance;

    private void Awake()
    {
        instance = this;

        DontDestroyOnLoad(gameObject);

        masterMixer = _masterMixer;

        _m_Source = GetComponent<AudioSource>();
        m_Source = _m_Source;
    }
    
    public void ChangeMusicVolume()
    {
        if (musicVolumeSlider.value == musicVolumeSlider.minValue)
            masterMixer.SetFloat("Music", -80f);
        else
            masterMixer.SetFloat("Music", musicVolumeSlider.value);
    }

    public void SetGraphicsSettings(int graphicsNum)
    {
        switch (graphicsNum)
        {
            case 0:
                GraphicLevel = GraphicLevels.Low; 
                break;
            case 1:
                GraphicLevel = GraphicLevels.Normal;
                break;
            case 2:
                GraphicLevel = GraphicLevels.High;
                break;
        }
    }
}
