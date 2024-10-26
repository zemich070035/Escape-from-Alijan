using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private Item testItem;

    [SerializeField] private GameObject[] RandomSpawningItems;
    [SerializeField] private Transform[] presets;
    private Transform[] lastingPresets;

    [SerializeField] private PostProcessVolume volume;
    private MotionBlur mb;
    private AutoExposure ae;
    private ColorGrading cg;
    private Vignette v;
    private AmbientOcclusion ao;

    private void Awake()
    {
        volume.profile.TryGetSettings(out mb);
        volume.profile.TryGetSettings(out ae);
        volume.profile.TryGetSettings(out cg);
        volume.profile.TryGetSettings(out v);
        volume.profile.TryGetSettings(out ao);
    }

    private void Start()
    {
        Bowl.KeySpawned = false;
        
        lastingPresets = presets;

        SetGraphics();
        
        SpawnItems();
    }
    
    public static void SwitchToMainMenu()
    {
        SceneManager.LoadScene("Menu");
    }

    private void SpawnItems()
    {
        ShuffleArray(presets);
        ShuffleArray(RandomSpawningItems);
        
        lastingPresets = presets;

        foreach (var item in RandomSpawningItems)
        {
            SpawnItem(item);
        }
    }

    private void SpawnItem(GameObject item)
    {
        var probablePresets = lastingPresets.Except(item.GetComponent<Item>().exludePresets).ToArray();
        var preset = probablePresets[Random.Range(0, probablePresets.Length)];

        Instantiate(item, preset.transform.position, preset.transform.rotation);

        lastingPresets = lastingPresets.Except(new Transform[] { preset }).ToArray();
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

            case GraphicLevels.Normal:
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
    void ShuffleArray(Transform[] array)
    {
        for (int item = 0; item < array.Length; item++)
        {
            var tmp = array[item];
            int random = Random.Range(item, array.Length);
            array[item] = array[random];
            array[random] = tmp;
        }
    }
}
