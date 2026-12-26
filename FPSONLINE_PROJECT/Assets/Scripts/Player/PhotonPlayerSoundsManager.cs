using UnityEngine;
using Photon.Pun;
using System.Collections;
using System.Collections.Generic;

public class PhotonPlayerSoundsManager : MonoBehaviourPun
{
    public AudioClip[] shootSFX;
    public AudioSource shootSource;

    [PunRPC]
    void RPC_PlayShootSound(byte _index)
    {
        shootSource.clip = shootSFX[_index];
        shootSource.Stop();
        shootSource.pitch = Random.Range(0.95f, 1.05f);
        shootSource.volume = 0.05f;
        shootSource.Play();
    }
    
}
