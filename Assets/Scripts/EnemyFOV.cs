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
    private Ray ray;

    private void Start()
    {
        ownerScript = owner.GetComponent<Enemy>();
        
        ray = new Ray(ownerScript.head.transform.position, ownerScript.playerPositionOnHead);
    }

    private void Update()
    {
        Debug.DrawLine(ownerScript.head.transform.position, ownerScript.playerPositionOnHead);
        Debug.Log(ownerScript.CanSeePlayer);
        
        if (isInSightArea == true && !blocked)
        {
            if (!Physics.Linecast(ownerScript.head.transform.position, ownerScript.playerPositionOnHead, 1 << 6))
            {
                ownerScript.CanSeePlayer = true;
            }
            else
            {
                ownerScript.CanSeePlayer = false;
            }
        }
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
