using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private Item testItem;

    public static List<Item> items = new List<Item>();
    [SerializeField] private Transform[] presets;
    private Transform[] lastingPresets;

    private void Awake()
    {
        lastingPresets = presets;
    }

    private void Start()
    {
        SpawnItems();
    }

    private void SpawnItems()
    {
        foreach (var item in items)
        {
            SpawnItem(item);
        }
    }

    private void SpawnItem(Item item)
    {
        if (item.randomSpawning)
        {
            var probablePresets = lastingPresets.Except(item.exludePresets).ToArray();
            var preset = probablePresets[Random.Range(0, probablePresets.Length)];

            item.transform.position = preset.position;
            item.transform.rotation = preset.rotation;

            var presetArray = new Transform[] { preset };

            lastingPresets = lastingPresets.Except(presetArray).ToArray();
        }
    }

    //private void Update()
    //{
    //    if (Input.GetKeyDown(KeyCode.R))
    //        SpawnItem(testItem);
    //}
}
