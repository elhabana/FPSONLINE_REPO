using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using Photon.Pun.UtilityScripts;

public class PlayerHitAndKillsManager : MonoBehaviour
{
    [Header("UI Animation Setup")]
    public Animation hitMarkerAnimation;
    public AudioSource hitMarkerAudioSource;

    [Space(10)]

    public Animation killMarkerAnimation;
    public AudioSource killMarkerAudioSource;


    public void GetHit(int _damage)
    {
        hitMarkerAudioSource.pitch = Random.Range(0.85f, 1.75f);
        hitMarkerAudioSource.volume = 0.2f;


        hitMarkerAnimation.Stop();
        hitMarkerAnimation.Play();
        hitMarkerAudioSource.Stop();
        hitMarkerAudioSource.Play();

        PhotonNetwork.LocalPlayer.AddScore(_damage);

    }

    public void GetKill(string _victimName)
    {
        killMarkerAudioSource.pitch = Random.Range(0.85f, 1.75f);
        killMarkerAudioSource.volume = 0.2f;


        killMarkerAnimation.Stop();
        killMarkerAnimation.Play();
        killMarkerAudioSource.Stop();
        killMarkerAudioSource.Play();

        PhotonNetwork.LocalPlayer.AddScore(100);
        LocalPlayerKDManager.Instance.GetKill();


        KillfeedManager.Instance.photonView.RPC("RPC_GetKill", RpcTarget.All, PhotonNetwork.LocalPlayer.NickName, _victimName);
    }
}
