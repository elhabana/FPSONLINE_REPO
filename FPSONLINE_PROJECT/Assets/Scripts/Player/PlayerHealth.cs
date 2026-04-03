using Photon.Pun;
using Photon.Realtime;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviourPun
{
    [Header("Health Setup")]
    public int maxHealth;

    [Space(10)]
    [Header("UI Setup")]
    [HideInInspector] public int health;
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
    public void RPC_TakeDamage(int damage, int attackerActorNumber)
    {
        if (!photonView.IsMine || health <= 0)
        {
            return;
        }

        health = Mathf.Max(0, health - damage);
        UpdateUI();

        if (health > 0)
        {
            return;
        }

        LocalPlayerKDManager.Instance?.OnDied();

        Player attacker = PhotonNetwork.CurrentRoom?.GetPlayer(attackerActorNumber);
        if (attacker != null && KillfeedManager.Instance != null)
        {
            KillfeedManager.Instance.photonView.RPC("RPC_RegisterKill", attacker, photonView.Owner.NickName);
            KillfeedManager.Instance.photonView.RPC("RPC_GetKill", RpcTarget.All, attacker.NickName, photonView.Owner.NickName);
        }

        RoomManager.Instance?.RespawnPlayer();
        PhotonNetwork.Destroy(gameObject);
    }
}
