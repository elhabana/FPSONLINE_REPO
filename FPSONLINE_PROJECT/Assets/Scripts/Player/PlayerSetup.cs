using UnityEngine;
using Photon.Pun;

public class PlayerSetup : MonoBehaviourPun
{

    public GameObject fpCamera;
    public Movement movement;


    private void Start()
    {
        fpCamera.SetActive(photonView.IsMine);
        movement.enabled = photonView.IsMine;
    }
}
