using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private Item testItem;

    //public static List<Item> RandomSpawningItems = new List<Item>();
    [SerializeField] private Item[] RandomSpawningItems;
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
}
