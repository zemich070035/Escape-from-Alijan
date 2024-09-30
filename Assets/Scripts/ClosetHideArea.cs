using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class CloseHideArea : MonoBehaviour
{
    private Enemy enemy;
    [SerializeField] private Door closetDoor;
    private bool playerIsInCloset;

    private void Update()
    {
        Debug.Log(closetDoor.opened);
        Debug.Log(Enemy.isPlayerHiding);
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Enter");
        
        if (other.gameObject.layer == 3 && enemy.CurrentMode != EnemyMode.Chasing)
        {
            StartCoroutine("WaitingForDoorToCloseCoroutine");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.layer == 3)
            Enemy.isPlayerHiding = false;

        StopCoroutine("WaitingForDoorToCloseCoroutine");
    }

    private IEnumerator WaitingForDoorToCloseCoroutine()
    {
        while (true)
        {
            if (closetDoor.opened == false)
            {
                Enemy.isPlayerHiding = true;
            }
            else
            {
                Enemy.isPlayerHiding = false;
            }

            yield return null;
        }
    }

    private void Start()
    {
        enemy = GameObject.FindGameObjectWithTag("Enemy").GetComponent<Enemy>();
    }
}
