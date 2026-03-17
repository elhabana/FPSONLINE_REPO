using UnityEngine;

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
        hitMarkerAnimation.Stop();
        hitMarkerAnimation.Play();

        hitMarkerAudioSource.pitch = Random.Range(0.85f, 1.75f);
        hitMarkerAudioSource.volume = 0.2f;

        hitMarkerAudioSource.Stop();
        hitMarkerAudioSource.Play();
    }

    public void GetKill()
    {
        killMarkerAnimation.Stop();
        killMarkerAnimation.Play();

        killMarkerAudioSource.pitch = Random.Range(0.85f, 1.75f);
        killMarkerAudioSource.volume = 0.2f;

        killMarkerAudioSource.Stop();
        killMarkerAudioSource.Play();
    }
}

        
    