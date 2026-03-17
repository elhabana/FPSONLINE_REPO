using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ReloadSoundManager : MonoBehaviour
{
   public AudioSource reloadSource;
   [Space(10)]
    public AudioClip magInClip;
    public AudioClip magOutClip;
    public AudioClip slideSoundClip;

    public void PlayMagInSound()
    {
        reloadSource.clip = magInClip;
        reloadSource.Stop();
        reloadSource.pitch = Random.Range(0.95f, 1.05f);
        reloadSource.volume = 0.05f;
        reloadSource.Play();
    }

    public void PlayMagOutSound()
    {
        reloadSource.clip = magOutClip;
        reloadSource.Stop();
        reloadSource.pitch = Random.Range(0.95f, 1.05f);
        reloadSource.volume = 0.05f;
        reloadSource.Play();
    }

    public void PlaySlideSound()
    {
        reloadSource.clip = slideSoundClip;
        reloadSource.Stop();
        reloadSource.pitch = Random.Range(0.95f, 1.05f);
        reloadSource.volume = 0.05f;
        reloadSource.Play();
    }
}
