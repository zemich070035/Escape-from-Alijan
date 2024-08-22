using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pipe : MonoBehaviour, IInteractable
{
    [SerializeField] private Item pipe;

    private void Start()
    {
        pipe.GetComponent<Rigidbody>().isKinematic = true;
        pipe.pickable = false;
    }

    public void Interact()
    {
        if (!pipe.pickable)
        {
            pipe.pickable = true;
            pipe.GetComponent<Rigidbody>().isKinematic = false;

            GetComponent<Collider>().enabled = false;
        }
    }
}
