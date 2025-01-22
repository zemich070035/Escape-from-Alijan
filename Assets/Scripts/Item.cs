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

    [SerializeField] public bool randomSpawning;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] public Vector3 SpawnPosition;
    [SerializeField] public Vector3 SpawnRotation;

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

    [SerializeField] public bool BreakAfterInteract;

    private void Update()
    {
        if (transform.position.y < -5f)
            ReturnToPlayer();

        if (PlayerControl.CurrentItemType == ItemType)
        {
            transform.localPosition = carryingPosition;
            transform.localRotation = Quaternion.Euler(carryingRotation);
        }
    }

    public void ReturnToPlayer()
    {
        transform.position = GameManager.instance.PlayerPositionOnFloor + new Vector3(0f, 2f, 0f);

        transform.rotation = Quaternion.identity;

        rb.velocity = Vector3.zero;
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

            pickable = false;
            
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

            pickable = true;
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
            //lastTimeFloorPosition = collision.contacts[collision.contacts.Length - 1].point;

            StartCoroutine("CheckIfItemFallsThroughFloor", collision.contacts[collision.contacts.Length - 1].point);
        } 
    }

    private IEnumerator CheckIfItemFallsThroughFloor(Vector3 startPos)
    {
        var timer = 0f;

        while (timer < 1f)
        {
            if (transform.position.y < startPos.y - 1f)
            {
                transform.position = startPos + new Vector3(0f, 2f, 0f);

                transform.rotation = Quaternion.identity;

                rb.velocity = Vector3.zero;
            }

            timer += Time.deltaTime;

            yield return null;
        }
    }

    public void MakeItemInChest()
    {
        pickable = false;

        GameManager.instance.StartItemInChestCoroutine(this);

        Debug.Log("Method");
    }

    protected virtual void Start()
    {
        if (!randomSpawning && spawnPoint != null)
            transform.position = spawnPoint.position;
        
        itemPos = GameObject.FindGameObjectWithTag("ItemPos");

        rb = gameObject.GetComponent<Rigidbody>();

        isItemInChest = false;

        Debug.Log("Started");
    }
}
