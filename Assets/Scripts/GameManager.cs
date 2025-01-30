using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    private Enemy enemy;

    public static bool GamePaused;
    [SerializeField] private GameObject mainSceneObjects;
    [SerializeField] private GameObject pauseObjects;
    [SerializeField] private GameObject[] otherInterfaceArray;
    [SerializeField] private GameObject canvas;
    private GameObject otherInterface;

    private bool GameStartedInThisGame;
    private bool _GameStarted;
    public bool GameStarted 
    {
        get { return _GameStarted; }

        private set
        {
            if (value == true && GameStartedInThisGame == false)
            {
                GameStartedInThisGame = true;

                enemy.StartEnemy();
            }
            
            _GameStarted = value;
        }
    }

    public Vector3 PlayerPositionOnFloor => player.transform.position - new Vector3(0f, player.GetComponent<CharacterController>().height / 2);

    [SerializeField] private Item testItem;

    [SerializeField] private GameObject[] SpawningItems;
    [SerializeField] private GameObject[] RandomSpawningItems;
    [SerializeField] private GameObject[] presets;
    private GameObject[] lastingPresets;
    private int orderInArray = 0;
    [SerializeField] private GameObject chestPreset;
    [SerializeField] private Door _chestLid;
    public static Door ChestLid;

    [SerializeField] private PostProcessVolume volume;
    private MotionBlur mb;
    private AutoExposure ae;
    private ColorGrading cg;
    private Vignette v;
    private AmbientOcclusion ao;

    private DifficultyLevels difficulty;

    [SerializeField] private TextMeshProUGUI messageText;
    [SerializeField] public RawImage BlackScreen;
    [SerializeField] private OptionsMenu localOptionsMenu;
    [SerializeField] private GameObject menuButton;

    [SerializeField] private RawImage blackScreen;

    [SerializeField] public MusicPlayer MusicPlayer;

    [SerializeField] private AudioClip silence;

    [SerializeField] public PlayerControl player;

    public static GameManager instance;

    private void Update()
    {
        if (PlayerControl.keyboardControls)
        {
            if (Input.GetKeyDown(KeyCode.Escape))
                ChangePauseState();

            if (Input.GetKeyDown(KeyCode.R))
            {
                ChangeCameraSensivity();
            }
        }
    }

    private void Awake()
    {
        Time.timeScale = 1f;

        instance = this;

        ChestLid = _chestLid;

        volume.profile.TryGetSettings(out mb);
        volume.profile.TryGetSettings(out ae);
        volume.profile.TryGetSettings(out cg);
        volume.profile.TryGetSettings(out v);
        volume.profile.TryGetSettings(out ao);

        PlayerControl.blocked = false;
        CameraControl.blocked = false;
        
        enemy = GameObject.FindGameObjectWithTag("Enemy").GetComponent<Enemy>();
        enemy.gameObject.SetActive(true);

        if (OptionsValuesManager.instance != null)
        {
            difficulty = OptionsValuesManager.DifficultyLevel;
        }
        else
        { 
            CameraControl.sensivity = 5f;

            difficulty = DifficultyLevels.Normal;
        }

        enemy = GameObject.FindGameObjectWithTag("Enemy").GetComponent<Enemy>();

        Enemy.isPlayerHiding = false;

        Bowl.KeySpawned = false;

        lastingPresets = presets;

        SetGraphics();

        SetDifficulty();

        SpawnItems();

        GameStarted = false;

        if (otherInterface == null)
        {
            otherInterface = Instantiate(new GameObject("otherInterface"), Vector3.zero, Quaternion.identity, canvas.transform);

            otherInterface.transform.SetAsFirstSibling();
            
            foreach (var i in otherInterfaceArray)
                if (i != null)
                    i.transform.parent = otherInterface.transform;
        }
        pauseObjects.SetActive(false);
        otherInterface.SetActive(true);

        messageText.gameObject.SetActive(false);
        
        if (OptionsValuesManager.DifficultyLevel != DifficultyLevels.Practice)
        {
            enemy.walkingSource.mute = false;

            enemy.walkingSource.enabled = true;
        }

        GameStartedInThisGame = false;

        OptionsValuesManager.instance.Options = localOptionsMenu;

        ChangeCameraSensivity();

        ChangePauseState();
        ChangePauseState();

        menuButton.SetActive(false);
    }

    private void Start()
    {
        CameraControl.sensivity = OptionsValuesManager.CameraSensivityOnSave;

        StartCoroutine("StartBlackScreen");
    }

    public void StartGame()
    {
        GameStarted = true;

        if (difficulty == DifficultyLevels.Practice)
            enemy.gameObject.SetActive(false);
        else
            enemy.gameObject.SetActive(true);
    }

    private IEnumerator StartBlackScreen()
    {
        BlackScreen.enabled = true;

        var blackColor = Color.black;
        blackColor.a = 1f;
        BlackScreen.color = blackColor;

        while (BlackScreen.color.a > 0f)
        {
            var tempColor = BlackScreen.color;
            tempColor.a -= 0.005f;

            BlackScreen.color = tempColor;

            yield return null;

            Debug.Log("Blackening");
            Debug.Log(BlackScreen.color.a);
        }
    }

    public void ShowMenuButton() => menuButton.SetActive(true);
    
    public void SwitchToMainMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene("Menu");
    }

    public void ChangePauseState(bool value)
    {
        if (!enemy.isKilling)
        {
            GamePaused = value;

            pauseObjects.SetActive(value);

            if (value == true)
            {
                Time.timeScale = 0f;

                otherInterface.SetActive(false);
            }
            else
            {
                Time.timeScale = 1f;

                otherInterface.SetActive(true);
            }
        }
    }

    public void ChangePauseState()
    {
        if (!enemy.isKilling)
        {
            var value = !pauseObjects.activeSelf;

            GamePaused = value;

            pauseObjects.SetActive(value);

            if (value == true)
            {
                Time.timeScale = 0f;

                otherInterface.SetActive(false);
            }
            else
            {
                Time.timeScale = 1f;

                otherInterface.SetActive(true);
            }
        }
    }

    public void StartBlackeningCoroutine(bool gameEnding) => StartCoroutine("BlackScreenCoroutine", gameEnding);
    
    public IEnumerator BlackScreenCoroutine(bool gameEnding)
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

        MusicPlayer.Clip = silence;

        yield return new WaitForSeconds(2f);

        if (gameEnding)
            GameManager.instance.SwitchToMainMenu();
    }

    private void SpawnItems()
    {
        ShuffleArray(presets);
        ShuffleArray(RandomSpawningItems);

        lastingPresets = presets;

        orderInArray = -1;

        foreach (var item in RandomSpawningItems)
        {
            SpawnItem(item);
        }

        foreach (var item in SpawningItems)
        {
            var m_Item = item.GetComponent<Item>();
            
            Instantiate(item, m_Item.SpawnPosition, Quaternion.Euler(m_Item.SpawnRotation));
        }
    }

    private void SpawnItem(GameObject item)
    {
        orderInArray++;
        
        var probablePresets = lastingPresets;
        if (item.GetComponent<Item>().ItemType == ItemTypes.ChestKey)
            probablePresets = lastingPresets.Except(new GameObject[] { chestPreset }).ToArray();

        var preset = probablePresets[Random.Range(0, probablePresets.Length)];

        Instantiate(item, preset.transform.position, preset.transform.rotation);

        if (preset.transform.position == chestPreset.transform.position)
        {
            RandomSpawningItems[orderInArray].GetComponent<Item>().MakeItemInChest();
        }

        lastingPresets = lastingPresets.Except(new GameObject[] { preset }).ToArray();

        item.GetComponent<Item>().pickable = true;
    }

    private IEnumerator MessagePlayerCoroutine(string message)
    {
        messageText.gameObject.SetActive(true);

        messageText.text = message;

        yield return new WaitForSeconds(2f);

        messageText.gameObject.SetActive(false);
    }
    
    public void MessagePlayer(string message) => StartCoroutine("MessagePlayerCoroutine", message);
    
    public void StartItemInChestCoroutine(Item item)
    {
        StartCoroutine(ItemInChestCoroutine(item));
    }
    
    private IEnumerator ItemInChestCoroutine(Item item)
    {
        Debug.Log("Coroutine Started!");
        
        item.pickable = false;

        item.isItemInChest = true;

        yield return new WaitUntil(() => item.chest.opened == true);

        Debug.Log("Chest lid opened!");
        
        item.pickable = true;

        item.isItemInChest = false;
    }

    private void SetGraphics()
    {
        switch (OptionsValuesManager.GraphicLevel)
        {
            case GraphicLevels.High:
                mb.active = true;
                ae.active = true;
                cg.active = true;
                ao.active = true;
                v.active = true;
                break;

            case GraphicLevels.Medium:
                mb.active = false;
                ae.active = true;
                cg.active = true;
                ao.active = true;
                v.active = true;
                break;

            case GraphicLevels.Low:
                mb.active = false;
                ae.active = true;
                cg.active = true;
                ao.active = false;
                v.active = true;
                break;
        }
    }
    
    private void SetDifficulty()
    {
        switch (difficulty)
        {
            case DifficultyLevels.Practice:
                break;

            case DifficultyLevels.Easy:
                enemy.Speed = 3.5f;
                break;

            case DifficultyLevels.Normal:
                enemy.Speed = 5f;
                break;

            case DifficultyLevels.Hard:
                enemy.Speed = 6.5f;
                break;
        }
    }

    void ShuffleArray(GameObject[] array)
    {
        for (int item = 0; item < array.Length; item++)
        {
            var tmp = array[item];
            int random = Random.Range(item, array.Length);
            array[item] = array[random];
            array[random] = tmp;
        }
    }

    public void ChangeCameraSensivity() => OptionsValuesManager.instance.ChangeCameraSensivity();

    public void ChangeMusicVolume() => OptionsValuesManager.instance.ChangeMusicVolume();
}
