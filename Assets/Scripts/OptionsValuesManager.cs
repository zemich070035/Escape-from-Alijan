using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public enum GraphicLevels { High, Medium, Low }

public enum DifficultyLevels { Practice, Easy, Normal, Hard }

public class OptionsValuesManager : MonoBehaviour
{
    public static string GraphicLevelName
    { 
        get
        {
            if (GraphicLevel == GraphicLevels.Low)
                return "Низкая";
            else if (GraphicLevel == GraphicLevels.Medium)
                return "Средняя";
            else
                return "Высокая";
        } 
    }
    public static GraphicLevels GraphicLevel { get; set; }

    public static string DifficultyLevelName
    {
        get
        {
            if (DifficultyLevel == DifficultyLevels.Practice)
                return "Практика";
            else if (DifficultyLevel == DifficultyLevels.Easy)
                return "Легко";
            else if (DifficultyLevel == DifficultyLevels.Normal)
                return "Нормально";
            else
                return "Сложно";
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
    
    public static OptionsValuesManager instance { get; private set; }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);

            return;
        }

        instance = this;

        DontDestroyOnLoad(gameObject);

        masterMixer = _masterMixer;

        _m_Source = GetComponent<AudioSource>();
        m_Source = _m_Source;

        Options = FindObjectOfType<OptionsMenu>(true);

        Options.LoadValues();

        SetGraphicsSettings(PlayerPrefs.GetInt("GraphicLevel"));
    }

    private void Update()
    {
        
    }

    private void OnLevelWasLoaded(int level)
    {
        Options = FindObjectOfType<OptionsMenu>(true);
    }

    public void AddStats(string playerPrefName) => PlayerPrefs.SetInt(playerPrefName, PlayerPrefs.GetInt(playerPrefName) + 1);

    public void ChangeMusicVolume()
    {
        if (Options.musicVolumeSlider.minValue == Options.musicVolumeSlider.value)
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
                PlayerPrefs.SetInt("GraphicLevel", 0);
                break;
            case 1:
                GraphicLevel = GraphicLevels.Medium;
                PlayerPrefs.SetInt("GraphicLevel", 1);
                break;
            case 2:
                GraphicLevel = GraphicLevels.High;
                PlayerPrefs.SetInt("GraphicLevel", 2);
                break;
        }

        Options.SetGraphicCaptionText();
    }
}
