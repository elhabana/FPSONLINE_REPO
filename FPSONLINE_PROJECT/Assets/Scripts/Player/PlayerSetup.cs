using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using TMPro;


public class PlayerSetup : MonoBehaviourPun
{

    public GameObject fpCamera;
    public Movement movement;

    public TextMeshProUGUI nameText;


    private void Start()
    {
        fpCamera.SetActive(photonView.IsMine);
        movement.enabled = photonView.IsMine;


        nameText.gameObject.SetActive(!photonView.IsMine);

        nameText.text = photonView.Owner.NickName;
    }
}
