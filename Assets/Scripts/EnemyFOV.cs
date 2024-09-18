using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyFOV : MonoBehaviour
{
    public static bool blocked = false;
    [SerializeField] public GameObject owner;
    private bool isInSightArea = false;
    [SerializeField] private Collider player;
    private Enemy ownerScript;
    private LayerMask enviromentLayerMask;

    private void Start()
    {
        ownerScript = owner.GetComponent<Enemy>();

        enviromentLayerMask = 6;
    }

    private void Update()
    {
        Debug.DrawLine(ownerScript.head.transform.position, ownerScript.playerPositionOnHead.position);
        
        if (isInSightArea == true && !blocked)
        {
            if (!Physics.Raycast(ownerScript.head.transform.position, ownerScript.playerPositionOnHead.position, 
                Vector3.Distance(ownerScript.head.transform.position, ownerScript.playerPositionOnHead.position), enviromentLayerMask))
                ownerScript.CanSeePlayer = true;
            else if (ownerScript.CanSeePlayer == true)
            {
                ownerScript.CanSeePlayer = false;
                ownerScript.OnSightExited();
            }
        }
        else if (ownerScript.CanSeePlayer == true)
        {
            ownerScript.CanSeePlayer = false;
            ownerScript.OnSightExited();
        }
        //else if (ownerScript.CanSeePlayer == true)
        //{
        //    ownerScript.CanSeePlayer = false;
        //    ownerScript.OnSightExited();
        //}
    }

    private void OnTriggerEnter(Collider other)
    {
        isInSightArea = true;
    }

    private void OnTriggerExit(Collider other)
    {
        isInSightArea = false;
    }
}
