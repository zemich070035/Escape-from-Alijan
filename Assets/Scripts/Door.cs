using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Door : MonoBehaviour, IInteractable
{
    [SerializeField] private float maxAngleOpening;
    [SerializeField] private float minAngleOpening;

    [SerializeField] private float openingSpeed;

    public bool locked = false;
    
    [SerializeField] private GameObject doorObject;

    private bool opened = false;

    private void Update()
    {
        if (!locked)
        {
            if (opened && transform.rotation.eulerAngles.y < maxAngleOpening)
            {
                transform.eulerAngles += new Vector3(0f, openingSpeed * Time.deltaTime, 0f);

                if (transform.eulerAngles.y > maxAngleOpening)
                    transform.eulerAngles = new Vector3(0f, maxAngleOpening, 0f);
            }

            else if (!opened && transform.rotation.eulerAngles.y > minAngleOpening)
            {
                transform.eulerAngles -= new Vector3(0f, openingSpeed * Time.deltaTime, 0f);

                if (transform.eulerAngles.y > maxAngleOpening)
                    transform.eulerAngles = new Vector3(0f, minAngleOpening, 0f);
            }
        }
    }

    public void Interact()
    {
        if (!locked)
            opened = !opened;
    }
}
