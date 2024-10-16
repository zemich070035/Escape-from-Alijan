using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class MusicPlayer : MonoBehaviour
{
    private AudioSource source;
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
