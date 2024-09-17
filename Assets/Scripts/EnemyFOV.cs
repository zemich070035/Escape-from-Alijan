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
        if (isInSightArea == true && !blocked)
        {
            if (!Physics.Raycast(ownerScript.head.transform.position, ownerScript.playerPositionOnHead, Vector3.Distance(ownerScript.head.transform.position, ownerScript.playerPositionOnHead), 1 << 6))
                Enemy.CanSeePlayer = true;
            else Enemy.CanSeePlayer = false;
        }
        else Enemy.CanSeePlayer = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        isInSightArea = true;
    }

    private void OnTriggerExit(Collider other)
    {
        isInSightArea = false;

        owner.GetComponent<Enemy>()?.OnSightExited();
    }
}
