using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public enum GraphicLevels { High, Medium, Low }

public enum DifficultyLevels { Practice, Easy, Normal, Hard }

public class OptionsValuesManager : MonoBehaviour
{
    public static string GraphicLevelName { get; private set; }
    private static GraphicLevels _graphicLevel;
    public static GraphicLevels GraphicLevel
    {
        get { return _graphicLevel; }

        set
        {
            _graphicLevel = value;

            switch (value)
            {
                case GraphicLevels.Low:
                    GraphicLevelName = "Низкая";
                    break;
                case GraphicLevels.Medium:
                    GraphicLevelName = "Средняя";
                    break;
                case GraphicLevels.High:
                    GraphicLevelName = "Высокая";
                    break;

            }
        }
    }
    public static DifficultyLevels DifficultyLevel = DifficultyLevels.Practice;
    
    public float CameraSensivity
    {
        get
        {
            return CameraControl.sensivity;
        }
    }

    public float MusicVolume
    {
        get
        {
            return Options.musicVolumeSlider.value;
        }
    }

    public static float CameraSensivityOnSave { get { return PlayerPrefs.GetFloat("Sensivity"); } }
    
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

    public void ChangeCameraSensivity()
    {
        CameraControl.sensivity = Options.sensivitySlider.value;
    }

    public void SetGraphicsSettings(int graphicsNum)
    {
        switch (graphicsNum)
        {
            case 0:
                GraphicLevel = GraphicLevels.Low; 
                break;
            case 1:
                GraphicLevel = GraphicLevels.Medium;
                break;
            case 2:
                GraphicLevel = GraphicLevels.High;
                break;
        }
    }
}
