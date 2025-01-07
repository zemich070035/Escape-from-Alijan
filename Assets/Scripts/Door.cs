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

    public bool doorIsOpened { get; private set; }    
    private bool _opened;
    public bool opened
    {
        get
        {
            return _opened;
        }

        set
        {
            if (opened != value && value == true && openedInThisGame == false && isStarterDoor == true)
                GameManager.instance.StartGame();
            
            if (opened != value)
                _opened = value;
        }
    }

    private bool openedInThisGame;

    [SerializeField] private bool dynamicCollider;
    private Collider m_Collider;

    [SerializeField] private bool isStarterDoor;

    private void Update()
    {
        if (dynamicCollider)
        {
            if (checkAxis(transform.localEulerAngles) != maxAngleOpening && checkAxis(transform.localEulerAngles) != minAngleOpening)
                SetPassingThrough(true);
            else
                SetPassingThrough(false);
        }
        
        if (!negative)
        {
            if (!locked)
            {
                if (opened && checkAxis(transform.localEulerAngles) < maxAngleOpening)
                {
                    transform.localEulerAngles += rotateAxis * openingSpeed * Time.deltaTime;

                    if (checkAxis(transform.localEulerAngles) > maxAngleOpening)
                        transform.localEulerAngles = rotateAxis * maxAngleOpening;
                }

                else if (!opened && checkAxis(transform.localEulerAngles) > minAngleOpening)
                {
                    transform.localEulerAngles -= rotateAxis * openingSpeed * Time.deltaTime;

                    if (checkAxis(transform.localEulerAngles) > maxAngleOpening)
                        transform.localEulerAngles = rotateAxis * minAngleOpening;
                }
            }
        }
        else
        {
            if (!locked)
            {
                if (opened && checkAxis(transform.localEulerAngles) > maxAngleOpening)
                {
                    transform.localEulerAngles -= rotateAxis * openingSpeed * Time.deltaTime;

                    if (checkAxis(transform.localEulerAngles) < checkAxis(axisToPositive(rotateAxis * maxAngleOpening)))
                        transform.localEulerAngles = rotateAxis * maxAngleOpening;
                }

                else if (!opened && checkAxis(transform.localEulerAngles) > minAngleOpening)
                {
                    transform.localEulerAngles += rotateAxis * openingSpeed * Time.deltaTime;

                    if (checkAxis(transform.localEulerAngles) < checkAxis(axisToPositive(rotateAxis * maxAngleOpening)))
                        transform.localEulerAngles = rotateAxis * minAngleOpening;
                }
            }
        }
    }

    private void Start()
    {
        if (maxAngleOpening < 0f)
            negative = true;
        else negative = false;

        openedInThisGame = false;

        if (dynamicCollider)
            m_Collider = GetComponent<Collider>();
    }

    private void SetPassingThrough(bool value)
    {
        if (value == false)
            m_Collider.excludeLayers = 1 << 4;
        else
            m_Collider.excludeLayers = 1 << 3;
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
            doorIsOpened = !doorIsOpened;
            
            opened = !opened;

            if (openingSound != null)
                AudioSource.PlayClipAtPoint(openingSound, transform.position);
        }
    }
}
