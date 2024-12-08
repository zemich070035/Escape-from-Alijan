using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MainDoor : MonoBehaviour, IInteractable
{
    public static int locks = 3;

    private bool keyOpened = false;

    private bool escaped;

    private Enemy enemy;
    private GameObject player;

    [SerializeField] private AudioClip lockedSound;
    [SerializeField] private AudioClip openingSound;
    [SerializeField] private AudioClip dogKeyOpeningSound;

    [SerializeField] TextMeshProUGUI congratingText;
    [SerializeField] TextMeshProUGUI timeText;

    private void Start()
    {
        locks = 3;
        
        enemy = GameObject.FindGameObjectWithTag("Enemy").GetComponent<Enemy>();
        player = GameObject.FindGameObjectWithTag("Player");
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
        }

        //Debug.Log(locks);
    }

    //private void Escape()
    //{
    //    escaped = true;

    //    Debug.Log("Escaped!");

    //    AudioSource.PlayClipAtPoint(openingSound, transform.position);
    //}
    
    private IEnumerator ShowData()
    {
        Enemy.isPlayerHiding = true;

        GameManager.instance.StartBlackeningCoroutine();

        yield return new WaitForSeconds(4f);

        StartCoroutine("ShowText", congratingText);

        yield return new WaitForSeconds(4f);

        timeText.text = WalkthroughTimer.endingTime;
        StartCoroutine("ShowText", timeText);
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
