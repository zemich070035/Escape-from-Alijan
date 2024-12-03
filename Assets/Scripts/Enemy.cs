using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public enum AnimationState { Walking, Idle, Kill }

public enum EnemyMode { Roaming, Chasing, Checking, CheckingSound, CheckingHidingPos, Killing }

public class Enemy : MonoBehaviour
{
    [SerializeField] private MusicPlayer musicPlayer;
    [SerializeField] private AudioClip usualTheme;
    [SerializeField] private AudioClip chaseTheme;
    [SerializeField] private AudioClip silence;

    [SerializeField] public AudioSource walkingSource;
    [SerializeField] private Speech speech;

    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private Animator mAnimator;

    [HideInInspector] public GameObject player;
    public Vector3 playerPositionOnGround => player.transform.position - new Vector3(0f, player.GetComponent<CharacterController>().height / 2);
    public Vector3 playerPositionOnHead => player.transform.position + new Vector3(0f, player.GetComponent<CharacterController>().height / 2);

    public float Speed { get { return agent.speed; } set { agent.speed = value; } }

    [SerializeField] private Camera killCamera;
    [SerializeField] private RawImage blackScreen;
    public bool EnemyStarted { get; private set; }
    
    public static GameObject currentHidingCheckingPosition;
    public static bool isPlayerHiding = false;
    private bool _canSeePlayer = false;
    public bool CanSeePlayer
    {
        get
        {
            return _canSeePlayer;
        }

        set
        {
            if (!isPlayerHiding)
            {
                if (CanSeePlayer != value)
                {

                    if (value == true)
                        CurrentMode = EnemyMode.Chasing;
                    else if (value == false)
                        CurrentMode = EnemyMode.Checking;

                }

                _canSeePlayer = value;
            }
            else
            {
                _canSeePlayer = false;

                CurrentMode = EnemyMode.CheckingSound;
            }
        }
    }

    [SerializeField] private Transform positionOnGround;

    [SerializeField] public GameObject head;

    [SerializeField] private GameObject[] waypoints;
    private int currentWaypoint;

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
                    if (!isKilling)
                    {
                        mAnimator.SetTrigger("IdleTrigger");
                    }
                    else CurrentMode = EnemyMode.Killing;

                    break;

                case AnimationState.Walking:
                    if (!isKilling)
                    {
                        mAnimator.SetTrigger("WalkingTrigger");
                    }
                    else CurrentMode = EnemyMode.Killing;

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

    public bool isKilling { get; private set; } = false;
    public EnemyMode CurrentMode
    {
        get 
        {
            return _currentMode;
        }
        set
        {
            _previousMode = _currentMode;
            _currentMode = value;
            
            switch (value)
            {
                case EnemyMode.Roaming:
                    if (!isKilling)
                    {
                        agent.autoBraking = true;

                        StopAllCoroutines();
                        StartCoroutine("RoamingCoroutine");
                    }
                    else CurrentMode = EnemyMode.Killing;

                    break;

                case EnemyMode.Chasing:
                    if (!isKilling)
                    {
                        if (_previousMode != _currentMode)
                        {
                            agent.autoBraking = false;

                            StopCoroutine("CheckingPlayerCoroutine");
                            StopCoroutine("RoamingCoroutine");
                            StartCoroutine("ChasingCoroutine");
                        }
                    }
                    else CurrentMode = EnemyMode.Killing;

                    break;

                case EnemyMode.Checking:
                    if (!isKilling)
                    {
                        agent.autoBraking = true;

                        StopCoroutine("ChasingCoroutine");
                        StartCoroutine("CheckingPlayerCoroutine");
                    }
                    else CurrentMode = EnemyMode.Killing;
                   
                    break;

                case EnemyMode.CheckingSound:

                    break;

                case EnemyMode.CheckingHidingPos:
                    StartCoroutine("CheckingHidingPosCoroutine", currentHidingCheckingPosition.transform.position);
                    break;

                case EnemyMode.Killing:
                    if (!isKilling)
                    {
                        isKilling = true;
                        Kill();
                    }
                    
                    break;
            }

            //Debug.Log(CurrentMode);
        }
    }

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        
        blackScreen.enabled = false;
        
        killCamera.gameObject.SetActive(false);

        CurrentMode = EnemyMode.Roaming;

        agent = gameObject.GetComponent<NavMeshAgent>();
        //mAnimator = gameObject.GetComponent<Animator>();

        EnemyFOV.blocked = false;

        player.GetComponent<Collider>().enabled = true;
        CanSeePlayer = false;

        agent.isStopped = false;

        CurrentAnimationState = AnimationState.Walking;

        killCamera.gameObject.SetActive(false);

        PlayerControl.blocked = false;

        head.transform.localRotation = Quaternion.identity;

        EnemyStarted = false;
        agent.isStopped = true;
        walkingSource.mute = true;
    }

    void Update()
    {
        if (isKilling)
        {
            head.transform.rotation = transform.rotation;
            head.transform.localRotation = Quaternion.identity;
        }
        else if (CurrentMode != EnemyMode.Chasing)
            head.transform.rotation = transform.rotation;

        if (GameManager.instance.GameStarted == false)
            walkingSource.mute = true;
    }

    public void StartEnemy()
    {
        if (OptionsValuesManager.DifficultyLevel != DifficultyLevels.Practice)
        {
            EnemyStarted = true;
            agent.isStopped = false;
            walkingSource.mute = false;
        }
    }

    private IEnumerator ChasingCoroutine()
    {
        speech.CurrentLine = EnemyLines.NoticingPlayer;
        
        CurrentAnimationState = AnimationState.Walking;
        walkingSource.mute = false;

        while (!isKilling)
        {
            agent.SetDestination(playerPositionOnGround);
            head.transform.LookAt(playerPositionOnHead);

            if (musicPlayer.Clip != chaseTheme && !isKilling)
                musicPlayer.Clip = chaseTheme;

            yield return null;
        }
    }

    public IEnumerator CheckingPlayerCoroutine()
    {
        var currentDestination = playerPositionOnGround;

        CurrentAnimationState = AnimationState.Walking;
        walkingSource.mute = false;

        agent.SetDestination(currentDestination);

        yield return new WaitForSeconds(1f);

        currentDestination = playerPositionOnGround;

        agent.SetDestination(currentDestination);

        yield return new WaitUntil(() => Vector3.Distance(positionOnGround.position, currentDestination) < 2f);

        CurrentAnimationState = AnimationState.Idle;
        walkingSource.mute = true;

        yield return new WaitForSeconds(5f);
        
        CurrentMode = EnemyMode.Roaming;
    }

    public IEnumerator CheckingSoundCoroutine(Vector3 checkingPos)
    {
        if (CurrentMode != EnemyMode.Chasing && CurrentMode != EnemyMode.Checking)
        {
            StopCoroutine("RoamingCoroutine");
            StopCoroutine("CheckingPlayerCoroutine");
            CurrentMode = EnemyMode.CheckingSound;

            CurrentAnimationState = AnimationState.Walking;
            walkingSource.mute = false;

            agent.SetDestination(checkingPos);

            yield return new WaitUntil(() => Vector3.Distance(positionOnGround.position, checkingPos) < 2f);

            CurrentAnimationState = AnimationState.Idle;
            walkingSource.mute = true;

            yield return new WaitForSeconds(5f);

            CurrentMode = EnemyMode.Roaming;
        }
    }

    private IEnumerator CheckingHidingPosCoroutine(Vector3 checkingPos)
    {
        StopCoroutine("RoamingCoroutine");
        StopCoroutine("ChasingCoroutine");
        StopCoroutine("CheckingPlayerCoroutine");

        CurrentAnimationState = AnimationState.Walking;
        walkingSource.mute = false;

        agent.SetDestination(checkingPos);

        yield return new WaitUntil(() => Vector3.Distance(positionOnGround.position, checkingPos) < 2f);

        CurrentAnimationState = AnimationState.Idle;
        walkingSource.mute = true;

        yield return new WaitForSeconds(5f);

        CurrentMode = EnemyMode.Roaming;
    }

    private IEnumerator RoamingCoroutine()
    {
        musicPlayer.Clip = usualTheme;

        //speech.CurrentLine = EnemyLines.LoosingPlayer;

        while (true)
        {
            GoToRandomWaypoint();

            CurrentAnimationState = AnimationState.Walking;
            walkingSource.mute = false;

            yield return new WaitUntil(() =>
                Vector3.Distance(positionOnGround.position, waypoints[currentWaypoint].transform.position) <= 1f);

            CurrentAnimationState = AnimationState.Idle;
            walkingSource.mute = true;

            yield return new WaitForSeconds(5f);
        }
    }

    public IEnumerator BlackScreenCoroutine()
    {
        yield return new WaitForSeconds(4f);

        blackScreen.enabled = true;
        
        var blackColor = Color.black;
        blackColor.a = 0f;
        blackScreen.color = blackColor;
        
        while (blackScreen.color.a < 1)
        {
            var tempColor = blackScreen.color;
            tempColor.a += 0.01f;

            blackScreen.color = tempColor;
            
            yield return null;

            Debug.Log("Blackening");
            Debug.Log(blackScreen.color.a);
        }

        musicPlayer.Clip = silence;

        yield return new WaitForSeconds(2f);

        GameManager.instance.SwitchToMainMenu();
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

    private void Kill()
    {
        walkingSource.mute = true;

        speech.CurrentLine = EnemyLines.CatchingPlayer;

        EnemyFOV.blocked = true;

        player.GetComponent<Collider>().enabled = false;
        CanSeePlayer = false;

        var killPosition = transform.position;

        agent.isStopped = true;

        CurrentAnimationState = AnimationState.Kill;

        killCamera.gameObject.SetActive(true);

        PlayerControl.blocked = true;
        transform.localPosition = Vector3.zero;

        transform.position = killPosition;

        CurrentAnimationState = AnimationState.Kill;

        //head.transform.rotation = transform.rotation;

        PlayerControl.DropItem();

        StartCoroutine("BlackScreenCoroutine");

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == player)
        {
            EnemyFOV.blocked = true;
            player.GetComponent<Collider>().enabled = false;
            CurrentMode = EnemyMode.Killing;
        }   
    }
}
