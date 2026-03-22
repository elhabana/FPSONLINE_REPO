using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using TMPro;


public class PlayerSetup : MonoBehaviourPun
{
    public static PlayerSetup Instance;

    public GameObject fpCamera;
    public Movement movement;
    public GameObject tpPlayer;

    public MouseLook mouseLook;
    public Sway sway;
    public Weapon weapon;

    public TextMeshProUGUI nameText;

    public GameObject AjustesMenu;

    public bool estaActivo = false;

    public bool IsGameBlocked => estaActivo;


    private void Start()
    {
        Instance = this;

        tpPlayer.SetActive(!photonView.IsMine);
        fpCamera.SetActive(photonView.IsMine);
        movement.enabled = photonView.IsMine;


        nameText.gameObject.SetActive(!photonView.IsMine);
        nameText.text = photonView.Owner.NickName;
    }

    public void Salir()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();
    }

    void Update()
    {
        if (photonView.IsMine)
        {
            

            if (Input.GetKeyDown(KeyCode.Escape))
                {
                    bool blockInput = (ChatManager.Instance != null && ChatManager.Instance.IsChatInputActive);

                    if (blockInput)
                    {
                        return;
                    }

                    estaActivo = !estaActivo;
                    AjustesMenu.SetActive(estaActivo);
                    mouseLook.enabled = !estaActivo; 
                    sway.enabled = !estaActivo;
                    weapon.enabled = !estaActivo;
                    Cursor.lockState = estaActivo ? CursorLockMode.None : CursorLockMode.Locked;
                    Cursor.visible = estaActivo;
                }

        }
    }
}
