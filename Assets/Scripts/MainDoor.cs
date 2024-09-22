using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainDoor : MonoBehaviour, IInteractable
{
    public static int locks = 3;

    private bool keyOpened = false;

    [SerializeField] private AudioClip lockedSound;

    private void Update()
    {
        if (locks == 0)
            Debug.Log("Escaped!");

        //Debug.Log(locks);
    }

    public void Interact()
    {
        if (PlayerControl.CurrentItemType != ItemTypes.DogKey || keyOpened == true)
            AudioSource.PlayClipAtPoint(lockedSound, transform.position);
        else
        {
            MainDoor.locks -= 1;
            keyOpened = true;
        }
    }
}
