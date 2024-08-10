using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemPos : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Entered");
    }

    private void OnTriggerExit(Collider other)
    {
        Debug.Log("Exited");
    }
}
