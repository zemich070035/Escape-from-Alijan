using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Door : MonoBehaviour, IInteractable
{
    [SerializeField] private float maxAngleOpening;
    [SerializeField] private float minAngleOpening;

    [SerializeField] public bool isClosetDoor;

    [SerializeField] private AudioClip openingSound;

    [SerializeField] private Vector3 rotateAxis = new Vector3(0f, 1f, 0f);

    private const float openingSpeed = 200f;

    public bool locked = false;
    private bool negative;

    public bool opened = false;

    private void Update()
    {
        if (!negative)
        {
            if (!locked)
            {
                if (opened && checkAxis(transform.rotation.eulerAngles) < maxAngleOpening)
                {
                    transform.eulerAngles += rotateAxis * openingSpeed * Time.deltaTime;

                    if (checkAxis(transform.rotation.eulerAngles) > maxAngleOpening)
                        transform.eulerAngles = rotateAxis * maxAngleOpening;
                }

                else if (!opened && checkAxis(transform.rotation.eulerAngles) > minAngleOpening)
                {
                    transform.eulerAngles -= rotateAxis * openingSpeed * Time.deltaTime;

                    if (checkAxis(transform.rotation.eulerAngles) > maxAngleOpening)
                        transform.eulerAngles = rotateAxis * minAngleOpening;
                }
            }
        }
        else
        {
            if (!locked)
            {
                if (opened && checkAxis(transform.rotation.eulerAngles) > maxAngleOpening)
                {
                    transform.eulerAngles -= rotateAxis * openingSpeed * Time.deltaTime;

                    if (checkAxis(transform.rotation.eulerAngles) < checkAxis(axisToPositive(rotateAxis * maxAngleOpening)))
                        transform.rotation = Quaternion.Euler(rotateAxis * maxAngleOpening);
                }

                else if (!opened && checkAxis(transform.localRotation.eulerAngles) > minAngleOpening)
                {
                    transform.eulerAngles += rotateAxis * openingSpeed * Time.deltaTime;

                    if (checkAxis(transform.localRotation.eulerAngles) < checkAxis(axisToPositive(rotateAxis * maxAngleOpening)))
                        transform.rotation = Quaternion.Euler(rotateAxis * minAngleOpening);
                }
            }
        }
    }

    private void Start()
    {
        if (maxAngleOpening < 0f)
            negative = true;
        else negative = false;
    }

    private float checkAxis(Vector3 axis)
    {
        if (axis.x != 0f)
            return axis.x;
        else if (axis.y != 0f)
            return axis.y;
        else if (axis.z != 0f)
            return axis.z;
        else return 0f;
    }

    private Vector3 axisToPositive(Vector3 axis)
    {
        return rotateAxis * 360f + axis;
    }

    public virtual void Interact()
    {
        if (!locked)
        {
            opened = !opened;

            if (openingSound != null)
                AudioSource.PlayClipAtPoint(openingSound, transform.position);
        }
    }
}
