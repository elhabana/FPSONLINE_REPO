using UnityEngine;
using Photon.Pun;
using TMPro;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;


public class PlayerHealth : MonoBehaviourPun
{
    
    [Header("Health Setup")]
    public int maxHealth;

    [Space(10)]
    [Header("UI Setup")]
    [HideInInspector]public int health;
    public TextMeshProUGUI healthText;
    public GameObject healthBarFill; 

    private RectTransform barRect;

    void Start()
    {
        health = maxHealth;
        barRect = healthBarFill.GetComponent<RectTransform>();
        UpdateUI();
    }


    private void UpdateUI()
    {
        healthText.text = $"{health}";
        float width = (float)health / maxHealth * 500f;
        barRect.sizeDelta = new Vector2(width, barRect.sizeDelta.y);
        
    }

    [PunRPC]
    public void RPC_TakeDamage(int _damage)
    {
        // Evita que la lógica de muerte se ejecute varias veces si el jugador ya está muerto.
        if (health <= 0)
        {
            return;
        }

        bool blockInput = (ChatManager.Instance != null && ChatManager.Instance.IsChatInputActive)
            || (PlayerSetup.Instance != null && PlayerSetup.Instance.IsGameBlocked);

        if (blockInput)
        {
            return;
        }

        health = Mathf.Max(0, health - _damage);

        if (photonView.IsMine)
        {
            UpdateUI();

            if (health <= 0)
            {

                LocalPlayerKDManager.Instance.OnDied();
                RoomManager.Instance.RespawnPlayer();
                PhotonNetwork.Destroy(gameObject);
            }
        } 


    }
}


