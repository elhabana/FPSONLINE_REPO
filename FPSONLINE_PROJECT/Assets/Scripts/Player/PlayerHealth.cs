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
    public Image damageOverlay;

    [Space(10)]
    [Header("Damage Feedback")]
    public AudioSource hurtAudioSource;
    public AudioClip[] hurtClips;
    public float damageOverlayFadeSpeed = 4f;
    public float damageOverlayMaxAlpha = 0.45f;
    public float damageOverlayDamageScale = 0.01f;

    private RectTransform barRect;
    private Color damageOverlayBaseColor;
    private float damageOverlayCurrentAlpha;

    void Start()
    {
        health = maxHealth;
        barRect = healthBarFill.GetComponent<RectTransform>();
        if (damageOverlay != null)
        {
            damageOverlayBaseColor = damageOverlay.color;
            damageOverlayCurrentAlpha = 0f;
            damageOverlay.color = new Color(
                damageOverlayBaseColor.r,
                damageOverlayBaseColor.g,
                damageOverlayBaseColor.b,
                0f);
        }

        UpdateUI();
    }

    void Update()
    {
        if (damageOverlay == null || damageOverlayCurrentAlpha <= 0f)
        {
            return;
        }

        damageOverlayCurrentAlpha = Mathf.MoveTowards(
            damageOverlayCurrentAlpha,
            0f,
            damageOverlayFadeSpeed * Time.deltaTime);

        damageOverlay.color = new Color(
            damageOverlayBaseColor.r,
            damageOverlayBaseColor.g,
            damageOverlayBaseColor.b,
            damageOverlayCurrentAlpha);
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

        ApplyDamage(damage);

        if (health > 0)
        {
            return;
        }

        HandleDeathFromPlayerDamage(attackerActorNumber);
    }

    public void TakeEnvironmentalDamage(int damage)
    {
        if (!photonView.IsMine || health <= 0)
        {
            return;
        }

        ApplyDamage(damage);

        if (health > 0)
        {
            return;
        }

        HandleEnvironmentalDeath();
    }

    private void ApplyDamage(int damage)
    {
        if (damage <= 0 || health <= 0)
        {
            return;
        }

        health = Mathf.Max(0, health - damage);
        PlayDamageFeedback(damage);
        UpdateUI();
    }

    private void PlayDamageFeedback(int damage)
    {
        if (!photonView.IsMine)
        {
            return;
        }

        if (damageOverlay != null)
        {
            float alphaGain = Mathf.Clamp(
                damage * damageOverlayDamageScale,
                0.08f,
                damageOverlayMaxAlpha);

            damageOverlayCurrentAlpha = Mathf.Max(damageOverlayCurrentAlpha, alphaGain);
            damageOverlay.color = new Color(
                damageOverlayBaseColor.r,
                damageOverlayBaseColor.g,
                damageOverlayBaseColor.b,
                damageOverlayCurrentAlpha);
        }

        if (hurtAudioSource == null || hurtClips == null || hurtClips.Length == 0)
        {
            return;
        }

        AudioClip hurtClip = hurtClips[Random.Range(0, hurtClips.Length)];
        if (hurtClip == null)
        {
            return;
        }

        hurtAudioSource.pitch = Random.Range(0.95f, 1.05f);
        hurtAudioSource.PlayOneShot(hurtClip);
    }

    private void HandleDeathFromPlayerDamage(int attackerActorNumber)
    {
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

    private void HandleEnvironmentalDeath()
    {
        LocalPlayerKDManager.Instance?.OnDied();
        RoomManager.Instance?.RespawnPlayer();
        PhotonNetwork.Destroy(gameObject);
    }
}
