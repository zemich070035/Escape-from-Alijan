using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MainDoor : MonoBehaviour, IInteractable
{
    public static int locks = 3;

    private bool keyOpened = false;

    [SerializeField] private AudioClip lockedSound;
    [SerializeField] private AudioClip openingSound;
    [SerializeField] private AudioClip dogKeyOpeningSound;

    private bool escaped;

    [SerializeField] TextMeshProUGUI congratingText;
    [SerializeField] TextMeshProUGUI timeText;
    [SerializeField] TextMeshProUGUI difficultyText;

    private void Start()
    {
        escaped = false;
        
        locks = 3;
    }

    private void Update()
    {   
        if (locks == 0 && !escaped)
        {
            escaped = true;
            
            Debug.Log("Escaped!");

            StartCoroutine("ShowData");

            Enemy.isPlayerHiding = true;

            PlayerControl.blocked = true;
            CameraControl.blocked = true;

            AudioSource.PlayClipAtPoint(openingSound, transform.position);

            OptionsValuesManager.instance.AddStats("GamesPlayed");

            OptionsValuesManager.instance.AddStats("GamesWon");

            switch (OptionsValuesManager.DifficultyLevel)
            {
                case DifficultyLevels.Easy:
                    OptionsValuesManager.instance.AddStats("GamesWonOnEasy");
                    break;

                case DifficultyLevels.Normal:
                    OptionsValuesManager.instance.AddStats("GamesWonOnNormal");
                    break;

                case DifficultyLevels.Hard:
                    OptionsValuesManager.instance.AddStats("GamesWonOnHard");
                    break;
            }
        }

        //Debug.Log(locks);
    }
    
    private IEnumerator ShowData()
    {
        Enemy.isPlayerHiding = true;

        GameManager.instance.StartBlackeningCoroutine(false);

        yield return new WaitForSeconds(6f);

        StartCoroutine("ShowText", congratingText);

        yield return new WaitForSeconds(4f);

        timeText.text = WalkthroughTimer.endingTime;
        StartCoroutine("ShowText", timeText);

        difficultyText.text = OptionsValuesManager.DifficultyLevelName;
        StartCoroutine("ShowText", difficultyText);

        yield return new WaitForSeconds(4f);

        GameManager.instance.ShowMenuButton();
    }

    private IEnumerator ShowText(TextMeshProUGUI text)
    {
        text.gameObject.SetActive(true);

        var alphaColor = text.color;
        alphaColor.a = 0f;
        text.color = alphaColor;

        while (text.color.a < 255)
        {
            var tempColor = text.color;
            tempColor.a += 0.01f;

            text.color = tempColor;

            yield return null;
        }
    }

    public void Interact()
    {
        //DEBUG
        if (PlayerControl.CurrentItemType == ItemTypes.Picklock)
            locks = 0;
        
        if (PlayerControl.CurrentItemType != ItemTypes.DogKey || keyOpened == true)
        {
            if (keyOpened == true)
                GameManager.instance.MessagePlayer("На двери еще висят замки: " + locks);
            else
                GameManager.instance.MessagePlayer("Нельзя использовать " + PlayerControl.CurrentItemName() + " на этом.");
        }
        else
        {
            locks -= 1;
            keyOpened = true;

            AudioSource.PlayClipAtPoint(dogKeyOpeningSound, transform.position);
        }
    }
}
