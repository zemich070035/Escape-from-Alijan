using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class HideArea : MonoBehaviour
{
    private Enemy enemy;
    [SerializeField] private Transform checkingPos;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == 3 && enemy.CurrentMode == EnemyMode.Chasing)
        {
            enemy.GetComponent<NavMeshAgent>().autoBraking = true;

            enemy.StopCoroutine("RoamingCoroutine");
            enemy.StopCoroutine("ChasingCoroutine");
            enemy.StopCoroutine("CheckingPlayerCoroutine");
            enemy.StartCoroutine("CheckingSoundCoroutine", checkingPos.position);

            Enemy.isPlayerHiding = true;
        }
        else if (enemy.CurrentMode == EnemyMode.Chasing)
        {
            Enemy.isPlayerHiding = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.layer == 3)
            Enemy.isPlayerHiding = false;
    }

    private void Start()
    {
        enemy = GameObject.FindGameObjectWithTag("Enemy").GetComponent<Enemy>();
    }
}
