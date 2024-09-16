using System.Collections;
using System;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public enum AnimationState { Walking, Idle, Kill }

public enum EnemyMode { Roaming, Chasing, Checking, Killing }

public class Enemy : MonoBehaviour
{
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private Animator mAnimator;

    [SerializeField] private GameObject player;
    public Vector3 playerPositionOnGround => player.transform.position - new Vector3(0f, player.GetComponent<CharacterController>().height / 2);
    public Vector3 playerPositionOnHead => player.transform.position + new Vector3(0f, player.GetComponent<CharacterController>().height / 2);

    [SerializeField] private Camera killCamera;
    [SerializeField] private RawImage blackScreen;

    public static bool CanSeePlayer;

    [SerializeField] private Transform positionOnGround;

    [SerializeField] public GameObject head;

    [SerializeField] private GameObject[] waypoints;
    private int currentWaypoint;

    private Vector3 checkingPos;

    private AnimationState _previousAnimationState;
    private AnimationState _currentAnimationState;
    private AnimationState CurrentAnimationState
    {
        get
        {
            return _currentAnimationState;
        }
        set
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

    private EnemyMode _previousMode;
    private EnemyMode _currentMode;
    public EnemyMode CurrentMode
    {
        get 
        {
            return _currentMode;
        }
        private set
        {
            _previousMode = _currentMode;
            _currentMode = value;

            switch (value)
            {
                case EnemyMode.Roaming:
                    agent.autoBraking = true;

                    StopAllCoroutines();
                    StartCoroutine("RoamingCoroutine");
                    break;

                case EnemyMode.Chasing:
                    if (_previousMode != _currentMode)
                    {
                        agent.autoBraking = false;

                        StopAllCoroutines();
                        StartCoroutine("ChasingCoroutine");
                    }

                    break;

                case EnemyMode.Checking:
                    agent.autoBraking = true;
                    break;
                case EnemyMode.Killing:
                    var killPosition = transform.position;

                    StopAllCoroutines();
                    agent.isStopped = true;

                    CurrentAnimationState = AnimationState.Kill;

                    killCamera.gameObject.SetActive(true);
                    Camera.main.gameObject.SetActive(false);

                    PlayerControl.blocked = true;
                    transform.localPosition = Vector3.zero;
                    transform.localRotation = Quaternion.identity;

                    CurrentAnimationState = AnimationState.Kill;

                    transform.position = killPosition;

                    StartCoroutine("BlackScreenCoroutine");
                    break;

            }
        }
    }

    private void Start()
    {
        killCamera.gameObject.SetActive(false);

        CurrentMode = EnemyMode.Roaming;

        agent = gameObject.GetComponent<NavMeshAgent>();
        //mAnimator = gameObject.GetComponent<Animator>();
    }

    void Update()
    {
        //if (agent.velocity != Vector3.zero)

        if (CanSeePlayer)
        {
            CurrentMode = EnemyMode.Chasing;
        }
        else
        {
            head.transform.rotation = transform.rotation;
        }

        if (Input.GetKeyDown(KeyCode.R))
            StartCoroutine("CheckingCoroutine", playerPositionOnGround);
    }

    public void OnSightExited()
    {
        StopAllCoroutines();
        StartCoroutine("CheckingCoroutine", playerPositionOnGround);

        Debug.Log("Exited");
    }

    private IEnumerator ChasingCoroutine()
    {
        CurrentAnimationState = AnimationState.Walking;

        while (true)
        {
            agent.SetDestination(playerPositionOnGround);
            head.transform.LookAt(playerPositionOnHead);

            yield return null;
        }
    }

    //private bool CheckDistanceTo(Vector3 to, float distance)
    //{
    //    if (positionOnGround.position.x - to.x <= 1f &&
    //        positionOnGround.position.y - to.y <= 1f &&
    //        positionOnGround.position.z - to.z <= 1f)
    //    {
    //        return true;
    //    }
    //    else return false;
    //}

    public IEnumerator CheckingCoroutine(Vector3 checkingPos)
    {
        CurrentMode = EnemyMode.Checking;

        CurrentAnimationState = AnimationState.Walking;

        agent.SetDestination(checkingPos);

        this.checkingPos = checkingPos;

        //StartCoroutine("testcoroutine", checkingPos);

        yield return new WaitUntil(() => Vector3.Distance(positionOnGround.position, checkingPos) < 2f);

        CurrentAnimationState = AnimationState.Idle;

        yield return new WaitForSeconds(5f);

        CurrentMode = EnemyMode.Roaming;
    }

    //IEnumerator GoToPredictableLastPos()
    //{
    //    CurrentAnimationState = AnimationState.Walking;

    //    agent.SetDestination(player.transform.position);

    //    yield return new WaitForSeconds(0.2f);

    //    Vector3 probablePlayerPos = player.transform.position;
    //    agent.SetDestination(probablePlayerPos);

    //    yield return new WaitUntil(() => transform.position == probablePlayerPos);

    //    yield return new WaitForSeconds(2f);

    //    CurrentMode = EnemyMode.Roaming;
    //}

    private IEnumerator RoamingCoroutine()
    {
        while (true)
        {
            GoToRandomWaypoint();

            CurrentAnimationState = AnimationState.Walking;

            yield return new WaitUntil(() =>
                Vector3.Distance(positionOnGround.position, waypoints[currentWaypoint].transform.position) <= 1f);

            CurrentAnimationState = AnimationState.Idle;

            yield return new WaitForSeconds(5f);
        }
    }

    private IEnumerator BlackScreenCoroutine()
    {
        yield return new WaitForSeconds(2f);

        var blackColor = Color.black;
        blackColor.a = 0f;
        blackScreen.color = blackColor;
        
        while (blackScreen.color.a < 255)
        {
            var tempColor = blackScreen.color;
            tempColor.a += 0.01f;

            blackScreen.color = tempColor;
            
            yield return null;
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

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == 3)
            CurrentMode = EnemyMode.Killing;
    }
}
