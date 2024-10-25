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

    [SerializeField] private AudioClip refuseSound;
    [SerializeField] private AudioClip proceedSound;

    private bool isOpened = false;

    public void Interact()
    {
        if (screenMaterial.color != openedColor && isOpened == false)
        {
            if (PlayerControl.CurrentItemType == ItemTypes.CodeSheet)
            {
                screenMaterial.color = openedColor;

                AudioSource.PlayClipAtPoint(proceedSound, transform.position);

                isOpened = true;

                MainDoor.locks -= 1;
            }
            else AudioSource.PlayClipAtPoint(refuseSound, transform.position);
        }
    }
    
    private void Start()
    {
        isOpened = false;
        
        screenMaterial = screen.GetComponent<Renderer>().material;

        screenMaterial.color = lockedColor;
    }
}
