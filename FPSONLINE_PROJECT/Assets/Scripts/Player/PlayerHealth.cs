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
        health = Mathf.Max(0, health - _damage);

        if (photonView.IsMine)
        {
            UpdateUI();

            if (health <= 0)
            {
                RoomManager.Instance.RespawnPlayer();
                Destroy(gameObject);
            }

        }
        else 

            if (health <= 0)
            {
                gameObject.SetActive(false);
                Destroy(gameObject);
            }   
    }

}
