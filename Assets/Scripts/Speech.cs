using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EnemyLines { NoticingPlayer, CatchingPlayer, LoosingPlayer }

public class Speech : MonoBehaviour
{
    private AudioSource source;
    
    [SerializeField] private AudioClip noticeSound;
    [SerializeField] private AudioClip catchSound;
    [SerializeField] private AudioClip loosingSound;

    private EnemyLines _currentLine;
    public EnemyLines CurrentLine
    {
        get
        {
            return _currentLine;
        }
        set
        {
            switch (value)
            {
                case EnemyLines.NoticingPlayer:
                    source.clip = noticeSound;
                    source.Play();
                    break;

                case EnemyLines.CatchingPlayer:
                    source.clip = catchSound;
                    source.Play();
                    break;

                case EnemyLines.LoosingPlayer:
                    source.clip = loosingSound;
                    source.Play();
                    break;
            }
        }
    }

    private void Start()
    {
        source = GetComponent<AudioSource>();
    }
}
