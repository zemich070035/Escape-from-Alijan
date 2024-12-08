using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private MusicPlayer musicPlayer;
    
    [SerializeField] private RawImage blackScreen;

    [SerializeField] private AudioClip silence;

    [SerializeField] private GameObject mainButtons;
    [SerializeField] private GameObject options;
    [SerializeField] private GameObject statsScreen;
    [SerializeField] private GameObject difficultyButtons;
    [SerializeField] private GameObject statsButton;

    public static MenuManager instance;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        blackScreen.gameObject.SetActive(false);

        SwitchOptions();
        OptionsValuesManager.instance.ChangeMusicVolume();
        SwitchOptions();

        Cursor.lockState = CursorLockMode.None;
    }

    private void SwitchToGameplay() => StartCoroutine("SwitchToGameplayCoroutine");
    
    private IEnumerator SwitchToGameplayCoroutine()
    {
        blackScreen.gameObject.SetActive(true);

        var blackColor = blackScreen.color;
        blackColor.a = 0f;
        blackScreen.color = blackColor;

        while (blackScreen.color.a < 1)
        {
            var tempColor = blackScreen.color;
            tempColor.a += 0.01f;

            blackScreen.color = tempColor;

            yield return null;

            Debug.Log("Blackening");
            Debug.Log(blackScreen.color.a);
        }

        musicPlayer.Clip = silence;

        yield return new WaitForSeconds(2f);

        SceneManager.LoadScene("Main");
    }

    public void StartGame(int difficulty)
    {
        switch (difficulty)
        {
            case 0:
                OptionsValuesManager.DifficultyLevel = DifficultyLevels.Practice;
                break;

            case 1:
                OptionsValuesManager.DifficultyLevel = DifficultyLevels.Easy;
                break;

            case 2:
                OptionsValuesManager.DifficultyLevel = DifficultyLevels.Normal;
                break;

            case 3:
                OptionsValuesManager.DifficultyLevel = DifficultyLevels.Hard;
                break;
        }

        SwitchToGameplay();
    }
    
    public void SwitchDifficulties()
    {
        options.SetActive(false);
        
        mainButtons.SetActive(!mainButtons.activeSelf);

        difficultyButtons.SetActive(!difficultyButtons.activeSelf);

        statsButton.SetActive(!statsButton.activeSelf);
    }

    public void SwitchOptions() => options.SetActive(!options.activeSelf);

    public void SwitchStats()
    {
        options.SetActive(false);
        
        mainButtons.SetActive(!mainButtons.activeSelf);

        statsScreen.SetActive(!statsScreen.activeSelf);
    }

    public void ChangeMusicVolume() => OptionsValuesManager.instance.ChangeMusicVolume();

    public void SetGraphicsSettings(int graphicsNum) => OptionsValuesManager.instance.SetGraphicsSettings(graphicsNum);

    public void ChangeCameraSensivity() => OptionsValuesManager.instance.ChangeCameraSensivity();
    
    public void Quit()
    {
        Application.Quit();
    }
}
