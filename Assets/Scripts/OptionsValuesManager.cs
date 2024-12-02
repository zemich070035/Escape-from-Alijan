using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public enum GraphicLevels { High, Normal, Low }

public enum DifficultyLevels { Practice, Easy, Normal, Hard }

public class OptionsValuesManager : MonoBehaviour
{
    public static GraphicLevels GraphicLevel = GraphicLevels.Low;
    public static DifficultyLevels DifficultyLevel = DifficultyLevels.Practice;
    
    public float CameraSensivity
    {
        get
        {
            if (Options != null)
                return CameraControl.sensivity;
            else
                return 5f;
        }
    }

    public float MusicVolume
    {
        get
        {
            if (Options != null)
            {
                masterMixer.GetFloat("Music", out float volume);

                return volume;
            }
            else
            {
                return 0f;
            }
        }
    }
    
    [SerializeField] private AudioMixer _masterMixer;
    private static AudioMixer masterMixer;

    [SerializeField] private AudioSource _m_Source;
    private static AudioSource m_Source;

    [HideInInspector] public OptionsMenu Options;
    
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
        if (Options.musicVolumeSlider.value == Options.musicVolumeSlider.minValue)
            masterMixer.SetFloat("Music", -80f);
        else
            masterMixer.SetFloat("Music", Options.musicVolumeSlider.value);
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
