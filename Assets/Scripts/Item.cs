using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.ProBuilder.Shapes;
using UnityEngine.AI;

public enum ItemTypes { None, Picklock, Brandy, Seeds, Strawberry, ParrotKey, ChestKey, Kebab, DogKey, Pipe, MetalSaw, Handle, CodeSheet }

public class Item : MonoBehaviour, IInteractable
{
    [HideInInspector] public bool isItemInChest = false;
    public Door chest => GameManager.ChestLid;
    
    [SerializeField] public string guiName;
    
    protected Rigidbody rb;

    private Enemy enemy;

    //[SerializeField] private bool loudFall;
    //private bool canBeLoud = false;

    [SerializeField] public bool randomSpawning;
    [SerializeField] private Transform spawnPoint;
    //[SerializeField] public GameObject excludePreset;
    //[SerializeField] private Transform[] ownPresets;
    
    private GameObject itemPos;
    [SerializeField] private Vector3 carryingPosition;
    [SerializeField] private Vector3 carryingRotation;
    [SerializeField] public Vector3 specialPosition;
    [SerializeField] public Vector3 specialRotation;

    [SerializeField] private Transform dropPoint;

    private const float throwForce = 150f;
    [SerializeField] private const float minDistanceToDrop = 1.5f;

    private bool canDrop;

    [SerializeField] private AudioClip fallingSound;

    public ItemTypes ItemType;
    
    public bool pickable;

    private Vector3 lastTimeFloorPosition;

    private void Update()
    {
        if (transform.position.y < -2f)
        {
            transform.position = lastTimeFloorPosition + new Vector3(0f, 2f, 0f);

            transform.rotation = Quaternion.identity;

            rb.velocity = Vector3.zero;
        }  
        
        if (PlayerControl.CurrentItemType == ItemType)
        {
            transform.localPosition = carryingPosition;
            transform.localRotation = Quaternion.Euler(carryingRotation);
        }
    }

    public virtual void Interact()
    {
        if (pickable)
        {
            PickUp();
        }
    }

    public void PickUp()
    {
        Debug.Log("Trying to pick up");
        
        if (PlayerControl.CurrentItem == null || PlayerControl.CurrentItem.canDrop)
        {
            Debug.Log("Picking up");
            
            canDrop = true;

            PlayerControl.CurrentItem?.Drop();
            PlayerControl.CurrentItemType = ItemType;
            PlayerControl.CurrentItem = GetComponent<Item>();

            StartHolding();
        }
        else if (PlayerControl.CurrentItem.canDrop == false)
            GameManager.instance.MessagePlayer("Текущий предмет упирается в окружение!");
    }
    
    public void StartHolding()
    {
        rb.isKinematic = true;
        GetComponent<Collider>().isTrigger = true;

        transform.parent = itemPos.transform;
        transform.localPosition = carryingPosition;
        transform.localRotation = Quaternion.Euler(carryingRotation);
    }
    
    public void Drop()
    {
        if (canDrop)
        {
            PlayerControl.CurrentItem = null;
            PlayerControl.CurrentItemType = ItemTypes.None;

            rb.isKinematic = false;
            GetComponent<Collider>().isTrigger = false;

            transform.parent = null;

            rb.AddForce(itemPos.transform.forward * (throwForce * rb.mass));
        }
        else
            GameManager.instance.MessagePlayer("Текущий предмет упирается в окружение!");
    }

    protected void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == 6 && PlayerControl.CurrentItemType == ItemType)
            canDrop = false;
    }

    protected void OnTriggerExit(Collider other)
    {
        if (other.gameObject.layer == 6 && PlayerControl.CurrentItemType == ItemType)
            canDrop = true;
    }

    protected void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Floor")
        {
            lastTimeFloorPosition = collision.contacts[collision.contacts.Length - 1].point;
        }
        
        //if (collision.gameObject.tag == "Floor" && PlayerControl.CurrentItemType != ItemType && loudFall)
        //{
        //    Debug.Log("Dropped!");

        //    if (enemy != null)
        //        if (!enemy.isKilling && enemy.CurrentMode != EnemyMode.Chasing && enemy.CurrentMode != EnemyMode.Checking)
        //        {
        //            enemy.GetComponent<NavMeshAgent>().autoBraking = true;

        //            enemy.StopCoroutine("RoamingCoroutine");
        //            enemy.StartCoroutine("CheckingSoundCoroutine", collision.GetContact(collision.contacts.Length - 1).point);
        //        }

        //    Debug.Log(canBeLoud);
            
        //    if (canBeLoud)
        //    {
        //        AudioSource.PlayClipAtPoint(fallingSound, collision.GetContact(collision.contacts.Length - 1).point);

        //        canBeLoud = false;
        //        StartCoroutine("SoundOverlapHandlerCoroutine");
        //    }
        //}   
    }

    //private IEnumerator ItemInChestCoroutine()
    //{
    //    pickable = false;

    //    isItemInChest = true;

    //    yield return new WaitUntil(() => chest.opened == true);

    //    pickable = true;

    //    isItemInChest = true;
    //}

    public void MakeItemInChest()
    {
        pickable = false;

        GameManager.instance.StartItemInChestCoroutine(this);

        Debug.Log("Method");
    }

    //protected virtual IEnumerator SoundOverlapHandlerCoroutine()
    //{
    //    Debug.Log("Started SoundOverlapHandlerCoroutine!");
        
    //    yield return new WaitForSeconds(1f);

    //    canBeLoud = true;
    //}

    protected virtual void Start()
    {
        //canBeLoud = false;

        //if (loudFall)
        //    StartCoroutine("SoundOverlapHandlerCoroutine");

        enemy = GameObject.FindGameObjectWithTag("Enemy").GetComponent<Enemy>();
        
        if (!randomSpawning && spawnPoint != null)
            transform.position = spawnPoint.position;
        
        itemPos = GameObject.FindGameObjectWithTag("ItemPos");
        rb = GetComponent<Rigidbody>();

        Debug.Log("Start");

        isItemInChest = false;
    }
}
