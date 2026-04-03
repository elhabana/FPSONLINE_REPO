using Photon.Pun;
using TMPro;
using UnityEngine;

public class PlayerSetup : MonoBehaviourPun
{
    public static PlayerSetup Instance;

    public GameObject fpCamera;
    public Movement movement;
    public GameObject tpPlayer;

    public MouseLook mouseLook;
    public Sway sway;
    public Weapon weapon;
    public WeaponSwitcher weaponSwitcher;

    public TextMeshProUGUI nameText;

    public GameObject AjustesMenu;

    public bool estaActivo = false;

    public bool IsGameBlocked => estaActivo;

    private void Start()
    {
        if (photonView.IsMine)
        {
            Instance = this;
        }

        if (weaponSwitcher == null)
        {
            weaponSwitcher = GetComponentInChildren<WeaponSwitcher>(true);
        }

        bool isMine = photonView.IsMine;

        tpPlayer.SetActive(!isMine);
        fpCamera.SetActive(isMine);
        movement.enabled = isMine;
        mouseLook.enabled = isMine;
        sway.enabled = isMine;
        weapon.enabled = isMine;

        if (weaponSwitcher != null)
        {
            weaponSwitcher.enabled = isMine;
        }

        nameText.gameObject.SetActive(!isMine);
        nameText.text = photonView.Owner.NickName;

        if (isMine)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            ChatManager.Instance?.SetChatVisible(true);
        }
    }

    public void Salir()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();
    }

    void Update()
    {
        if (!photonView.IsMine)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            bool blockInput = ChatManager.Instance != null && ChatManager.Instance.IsChatInputActive;

            if (blockInput)
            {
                return;
            }

            estaActivo = !estaActivo;
            AjustesMenu.SetActive(estaActivo);
            mouseLook.enabled = !estaActivo;
            sway.enabled = !estaActivo;
            weapon.enabled = !estaActivo;

            if (weaponSwitcher != null)
            {
                weaponSwitcher.enabled = !estaActivo;
            }

            Cursor.lockState = estaActivo ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = estaActivo;
        }
    }
}
