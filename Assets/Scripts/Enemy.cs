using System.Collections;
using System;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

public enum EnemyMode { Roaming, Chasing }

public class Enemy : MonoBehaviour
{
    private NavMeshAgent agent;
    [SerializeField] private GameObject player;
    public static bool CanSeePlayer;
    public static EnemyMode CurrentMode;

    [SerializeField] Transform positionOnGround;
    public GameObject head { get; private set; }

    [SerializeField] private GameObject[] waypoints;
    private int currentWaypoint;

    public UnityEvent OnCloseToPlayer;
    public static Action canSeePlayerChanged;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        head = GameObject.FindWithTag("Head");
    }

    void Update()
    {
        if (CurrentMode == EnemyMode.Roaming)
        {
            agent.autoBraking = true;
        }
        
        if (CanSeePlayer)
        {
            StopAllCoroutines();
            
            agent.autoBraking = false;
            CurrentMode = EnemyMode.Chasing;
            
            agent.SetDestination(player.transform.position);
            head.transform.LookAt(player.transform.position);
        }
        else
        {
            head.transform.rotation = transform.rotation;
        }

        if (Vector3.Distance(transform.position, player.transform.position) < 1.1f)
            OnCloseToPlayer?.Invoke();

        if (Input.GetKeyDown(KeyCode.R))
            StartCoroutine(RoamingCoroutine());
    }

    public void OnSightExited()
    {
        StartCoroutine(GoToPredictableLastPos());
        Debug.Log("Exited");
    }

    IEnumerator GoToPredictableLastPos()
    {
        agent.SetDestination(player.transform.position);

        yield return new WaitForSeconds(0.2f);

        Vector3 probablePlayerPos = player.transform.position;
        agent.SetDestination(probablePlayerPos);

        yield return new WaitUntil(() => transform.position == probablePlayerPos);

        yield return new WaitForSeconds(2f);

        CurrentMode = EnemyMode.Roaming;
    }

    private IEnumerator RoamingCoroutine()
    {
        while (CurrentMode == EnemyMode.Roaming)
        {
            GoToRandomWaypoint();

            yield return new WaitUntil(() => 
                Vector3.Distance(positionOnGround.position, waypoints[currentWaypoint].transform.position) <= 0.5 &&
                Vector3.Distance(positionOnGround.position, waypoints[currentWaypoint].transform.position) >= -0.5);

            yield return new WaitForSeconds(5f);
        }
    }
    
    private void GoToRandomWaypoint()
    {
        while (true)
        {
            var nextWaypoint = UnityEngine.Random.Range(0, waypoints.Length);

            if (nextWaypoint != currentWaypoint)
            {
                currentWaypoint = nextWaypoint;
                agent.SetDestination(waypoints[currentWaypoint].transform.position);

                break;
            }
        }
    }
}
