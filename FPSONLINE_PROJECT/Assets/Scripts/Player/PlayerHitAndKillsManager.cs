using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PlayerHitAndKillsManager : MonoBehaviour
{
    [Header("UI Animation Setup")]
    public Animation hitMarkerAnimation;
    public AudioSource hitMarkerAudioSource;

    [Space(10)]

    public Animation killMarkerAnimation;
    public AudioSource killMarkerAudioSource;


    public void GetHit()
    {
        hitMarkerAudioSource.pitch = Random.Range(0.85f, 1.75f);
        hitMarkerAudioSource.volume = 0.2f;


        hitMarkerAnimation.Stop();
        hitMarkerAnimation.Play();
        hitMarkerAudioSource.Stop();
        hitMarkerAudioSource.Play();

    }

    public void GetKill()
    {
        killMarkerAudioSource.pitch = Random.Range(0.85f, 1.75f);
        killMarkerAudioSource.volume = 0.2f;


        killMarkerAnimation.Stop();
        killMarkerAnimation.Play();
        killMarkerAudioSource.Stop();
        killMarkerAudioSource.Play();

    }
}

        
    