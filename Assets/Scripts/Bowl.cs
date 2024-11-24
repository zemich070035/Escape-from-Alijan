using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class Bowl : MonoBehaviour, IInteractable
{
    private readonly ItemTypes[] bowlItems = new ItemTypes[] { ItemTypes.Brandy, ItemTypes.Strawberry, ItemTypes.Kebab };

    private List<GameObject> itemsInBowl = new List<GameObject>();
    public static byte itemsInBowlCount;

    public static bool KeySpawned;
    [SerializeField] private GameObject key;
    public static float SpawnKeyTimer { get; private set; } = 5f;

    private void Start()
    {
        KeySpawned = false;
        itemsInBowl = new List<GameObject>();
        itemsInBowlCount = 0;
    }

    public void Interact()
    {
        if (bowlItems.Contains(PlayerControl.CurrentItemType))
        {
            var item = PlayerControl.CurrentItem;
            
            PlayerControl.CurrentItem = null;
            PlayerControl.CurrentItemType = ItemTypes.None;

            item.pickable = false;
            item.GetComponent<Rigidbody>().isKinematic = true;

            item.transform.parent = transform;

            item.transform.localPosition = item.specialPosition;
            item.transform.localRotation = Quaternion.Euler(item.specialRotation);

            itemsInBowlCount++;
            itemsInBowl.Add(item.gameObject);
        }
        else
            GameManager.instance.MessagePlayer("Нельзя использовать " + PlayerControl.CurrentItemName() + " на этом.");
    }

    public void SpawnKey()
    {
        GameManager.instance.MessagePlayer("Кажется, собака дала ключ.");
        
        if (!KeySpawned)
        {
            foreach (var i in itemsInBowl)
            {
                Destroy(i);
            }

            Instantiate(key, transform.position + Vector3.up, Quaternion.Euler(key.GetComponent<Item>().specialRotation));
            KeySpawned = true;
        }
    }
}
