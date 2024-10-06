using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainDoor : MonoBehaviour, IInteractable
{
    public static int locks = 3;

    private bool keyOpened = false;

    private bool escaped;

    [SerializeField] private AudioClip lockedSound;
    [SerializeField] private AudioClip openingSound;

    private void Update()
    {
        if (locks == 0 && !escaped)
        {
            escaped = true;
            
            Debug.Log("Escaped!");

            AudioSource.PlayClipAtPoint(openingSound, transform.position);
        }   

        //Debug.Log(locks);
    }

    public void Interact()
    {
        //DEBUG

        if (PlayerControl.CurrentItemType == ItemTypes.Picklock)
            locks = 0;
        
        if (PlayerControl.CurrentItemType != ItemTypes.DogKey || keyOpened == true)
            AudioSource.PlayClipAtPoint(lockedSound, transform.position);
        else
        {
            locks -= 1;
            keyOpened = true;
        }
    }
}
