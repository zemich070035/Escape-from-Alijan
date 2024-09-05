using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CodeLock : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject screen;
    [SerializeField] private Color lockedColor;
    [SerializeField] private Color openedColor;
    private Material screenMaterial;

    //[SerializeField] private MainDoor mainDoor;

    private AudioSource audioSource;
    [SerializeField] private AudioClip refuseSound;
    [SerializeField] private AudioClip proceedSound;

    public void Interact()
    {
        if (screenMaterial.color != openedColor)
        {
            if (PlayerControl.CurrentItemType == ItemTypes.CodeSheet)
            {
                screenMaterial.color = openedColor;

                AudioSource.PlayClipAtPoint(proceedSound, transform.position);
            }
            else AudioSource.PlayClipAtPoint(refuseSound, transform.position);
        }

        MainDoor.locks -= 1;
    }
    
    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        screenMaterial = screen.GetComponent<Renderer>().material;

        screenMaterial.color = lockedColor;
    }
}
