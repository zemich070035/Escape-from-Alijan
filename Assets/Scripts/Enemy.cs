using System.Collections;
using System;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

public enum AnimationState { Walking, Idle, Kill }

public enum EnemyMode { Roaming, Chasing, GoingToSound }

public class Enemy : MonoBehaviour
{
    [SerializeField] private NavMeshAgent agent;
    private Animator mAnimator;

    [SerializeField] private GameObject player;

    public static bool CanSeePlayer;

    [SerializeField] private Transform positionOnGround;

    [SerializeField] public GameObject head;

    [SerializeField] private GameObject[] waypoints;
    private int currentWaypoint;

    public UnityEvent OnCloseToPlayer;

    private AnimationState _currentAnimationState = AnimationState.Idle;
    private AnimationState CurrentAnimationState
    {
        get
        {
            return _currentAnimationState;
        }
        set
        {
            if (value != _currentAnimationState)
            {
                switch (value)
                {
                    case AnimationState.Idle:
                        mAnimator.SetTrigger("IdleTrigger");
                        break;

                    case AnimationState.Walking:
                        mAnimator.SetTrigger("WalkingTrigger");
                        break;

                    case AnimationState.Kill:
                        mAnimator.SetTrigger("KillTrigger");
                        break;

                    default:
                        _currentAnimationState = value;
                        break;
                }
            }
        }
    }

    private EnemyMode _previousMode = EnemyMode.Roaming;
    private EnemyMode _currentMode;
    public EnemyMode CurrentMode
    {
        get 
        {
            return _currentMode;
        }
        private set
        {
            _previousMode = CurrentMode;
            _currentMode = value;

            switch (value)
            {
                case EnemyMode.Roaming:
                    agent.autoBraking = true;

                    StartCoroutine("RoamingCoroutine");
                    break;

                case EnemyMode.Chasing:
                    agent.autoBraking = false;

                    StopAllCoroutines();
                    StartCoroutine("ChasingCoroutine");

                    break;

                case EnemyMode.GoingToSound:
                    agent.autoBraking = true;

                    CurrentAnimationState = AnimationState.Walking;
                    break;
            }
        }
    }

    private void Start()
    {
        CurrentMode = EnemyMode.Roaming;

        //agent = gameObject.GetComponent<NavMeshAgent>();
        mAnimator = GetComponent<Animator>();
    }

    void Update()
    {
        if (agent.velocity != Vector3.zero)
            
        
        agent = GetComponent<NavMeshAgent>();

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
            //head.transform.rotation = transform.rotation;
        }

        if (Vector3.Distance(transform.position, player.transform.position) < 1.1f)
            OnCloseToPlayer?.Invoke();

        if (Input.GetKeyDown(KeyCode.R))
            mAnimator.SetTrigger("WalkingTrigger");
    }

    public void OnSightExited()
    {
        StopAllCoroutines();
        StartCoroutine("GoToPredictableLastPos");
        Debug.Log("Exited");
    }

    IEnumerator ChasingCoroutine()
    {
        CurrentAnimationState = AnimationState.Walking;

        while (true)
        {
            agent.SetDestination(player.transform.position);
            head.transform.LookAt(player.transform.position);

            yield return null;
        }
    }
    
    IEnumerator GoToPredictableLastPos()
    {
        CurrentAnimationState = AnimationState.Walking;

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
        while (true)
        {
            GoToRandomWaypoint();

            mAnimator.SetTrigger("WalkingTrigger");

            yield return new WaitUntil(() =>
                Vector3.Distance(positionOnGround.position, waypoints[currentWaypoint].transform.position) <= 0.5 &&
                Vector3.Distance(positionOnGround.position, waypoints[currentWaypoint].transform.position) >= -0.5);

            CurrentAnimationState = AnimationState.Idle;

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
