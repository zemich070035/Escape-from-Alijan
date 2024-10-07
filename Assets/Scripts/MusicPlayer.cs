using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicPlayer : MonoBehaviour
{
    private AudioSource source;

    [SerializeField] private AudioClip testClip;
    private AudioClip _clip;
    public AudioClip Clip
    {
        get
        {
            return _clip;
        }

        set
        {
            if (Clip != value)
            {
                _clip = value;

                StopCoroutine("ChangeMusicCoroutine");
                StartCoroutine("ChangeMusicCoroutine", value);
            }
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Y))
            StartCoroutine(ChangeMusicCoroutine(testClip));
    }

    private IEnumerator ChangeMusicCoroutine(AudioClip song)
    {
        float maxVolume = 1f;

        while (source.volume > 0)
        {
            source.volume -= 0.01f;

            Debug.Log(source.volume);

            yield return null;
        }

        source.clip = song;

        source.Play();

        while (source.volume < maxVolume)
        {
            source.volume += 0.01f;

            Debug.Log(source.volume);

            yield return null;
        }
    }
    
    private void Start()
    {
        source = GetComponent<AudioSource>();
    }
}
