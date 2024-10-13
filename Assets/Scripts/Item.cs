using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.ProBuilder.Shapes;
using UnityEngine.AI;

public enum ItemTypes { None, Picklock, Brandy, Seeds, Strawberry, ParrotKey, ChestKey, Kebab, DogKey, Pipe, MetalSaw, Handle, CodeSheet }

public class Item : MonoBehaviour, IInteractable
{
    [SerializeField] public string guiName;
    
    protected Rigidbody rb;

    private Enemy enemy;

    [SerializeField] private bool loudFall;
    private bool canBeLoud = false;

    [SerializeField] public bool randomSpawning;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] public Transform[] exludePresets;
    [SerializeField] private Transform[] ownPresets;
    
    private GameObject itemPos;
    [SerializeField] private Vector3 carryingPosition;
    [SerializeField] private Vector3 carryingRotation;
    [SerializeField] public Vector3 specialPosition;
    [SerializeField] public Vector3 specialRotation;

    private const float throwForce = 150f;
    [SerializeField] private const float minDistanceToDrop = 1.5f;

    private bool canDrop;

    [SerializeField] private AudioClip fallingSound;

    public ItemTypes ItemType;
    
    public bool pickable = true;
    
    public virtual void Interact()
    {
        if (pickable)
        {
            PickUp();
        }
    }

    public void PickUp()
    {
        if (PlayerControl.CurrentItem == null || PlayerControl.CurrentItem.canDrop)
        {
            canDrop = true;

            PlayerControl.CurrentItem?.Drop();
            PlayerControl.CurrentItemType = ItemType;
            PlayerControl.CurrentItem = GetComponent<Item>();

            StartHolding();
        }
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
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == 6 && PlayerControl.CurrentItemType == ItemType)
            canDrop = false;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.layer == 6 && PlayerControl.CurrentItemType == ItemType)
            canDrop = true;
    }

    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log(collision.gameObject.tag == "Floor");
        
        if (collision.gameObject.tag == "Floor" && PlayerControl.CurrentItemType != ItemType && canBeLoud)
        {
            Debug.Log("Dropped!");

            if (!enemy.isKilling && enemy.CurrentMode != EnemyMode.Chasing)
            {
                enemy.GetComponent<NavMeshAgent>().autoBraking = true;

                enemy.StopCoroutine("RoamingCoroutine");
                enemy.StartCoroutine("CheckingSoundCoroutine", collision.GetContact(collision.contacts.Length - 1).point);
            }
            else if (!enemy.isKilling)
                enemy.CurrentMode = EnemyMode.Killing;

            AudioSource.PlayClipAtPoint(fallingSound, collision.GetContact(collision.contacts.Length - 1).point);
        }   
    }

    public void SpawnOnPreset()
    {
        transform.position = spawnPoint.position;
    }

    private IEnumerator LoudSpawnCoroutine()
    {
        if (loudFall)
        {
            canBeLoud = false;

            yield return new WaitForSeconds(2f);

            canBeLoud = true;
        }
    }

    protected virtual void Start()
    {
        StartCoroutine("LoudSpawnCoroutine");
        
        enemy = GameObject.FindGameObjectWithTag("Enemy").GetComponent<Enemy>();
        
        if (!randomSpawning && spawnPoint != null)
            transform.position = spawnPoint.position;
        
        itemPos = GameObject.FindGameObjectWithTag("ItemPos");
        rb = GetComponent<Rigidbody>();

        //if (randomSpawning)
        //    GameManager.RandomSpawningItems.Add(GetComponent<Item>());
    }

    private void OnDestroy()
    {
        Debug.Log("Destroyed " + ItemType);
    }

    private void Update()
    {
        if (PlayerControl.CurrentItem == GetComponent<Item>())
        {
            transform.localPosition = carryingPosition;
            transform.localRotation = Quaternion.Euler(carryingRotation);
        }

        //
        //(canDrop);
    }
}
