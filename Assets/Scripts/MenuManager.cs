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

    [SerializeField] private GameObject options;

    private void Start()
    {
        blackScreen.gameObject.SetActive(false);

        Cursor.lockState = CursorLockMode.None;
    }

    public void SwitchToGameplay() => StartCoroutine("SwitchToGameplayCoroutine");
    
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

    public void SwitchOptions()
    {
        options.SetActive(!options.activeInHierarchy);
    }

    public void Quit()
    {
        Application.Quit();
    }
}
