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

    private void Start()
    {
        ownerScript = owner.GetComponent<Enemy>();
    }

    private void Update()
    {
        Debug.DrawLine(ownerScript.head.transform.position, ownerScript.playerPositionOnHead);
        
        if (isInSightArea == true && !blocked)
        {
            if (!Physics.Linecast(ownerScript.head.transform.position, ownerScript.playerPositionOnHead, out var hit, 1 << 6))
            {
                ownerScript.CanSeePlayer = true;
            }
            else if (hit.collider.gameObject.tag == "VisibleThroughEnviroment")
            {
                ownerScript.CanSeePlayer = true;
            }
            else
            {
                ownerScript.CanSeePlayer = false;
            }

            if (Physics.Linecast(ownerScript.head.transform.position, ownerScript.playerPositionOnHead, 1 << 13))
            {
                ownerScript.CanSeePlayer = false;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == 3)
            isInSightArea = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.layer == 3)
            isInSightArea = false;
    }
}
