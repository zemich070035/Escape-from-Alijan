using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private Item testItem;

    //public static List<Item> RandomSpawningItems = new List<Item>();
    [SerializeField] private Item[] RandomSpawningItems;
    [SerializeField] private Transform[] presets;
    private Transform[] lastingPresets;

    private void Start()
    {
        Bowl.KeySpawned = false;
        
        lastingPresets = presets;

        SpawnItems();
    }
    
    public static void SwitchToMainMenu()
    {
        SceneManager.LoadScene("Menu");
    }

    private void SpawnItems()
    {
        lastingPresets = presets;

        foreach (var item in RandomSpawningItems)
        {
            SpawnItem(item);
        }
    }

    private void SpawnItem(Item item)
    {
        Instantiate(item);
        
        var probablePresets = lastingPresets.Except(item.exludePresets).ToArray();
        var preset = probablePresets[Random.Range(0, probablePresets.Length)];

        item.transform.position = preset.position;
        item.transform.rotation = preset.rotation;

        var presetArray = new Transform[] { preset };

        lastingPresets = lastingPresets.Except(presetArray).ToArray();
    }
}
