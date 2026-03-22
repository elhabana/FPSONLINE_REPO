using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using TMPro;
using UnityEngine.UI;
using System;
using System.Linq;
using System.Runtime.CompilerServices;
using NUnit.Framework;


public class Weapon : MonoBehaviourPun
{
    public static Weapon Instance;

    [Header("Weapon Stats")]
    public float fireRate = 15f;
    public int damagePerShot = 25;
    public float hitscanDistance = 150f;
    [Space]
    public float spread = 0.05f;
    public float spreadWhileScoped = 0f;
    public int pelletsCount = 1;
    private float timeUntilAllowNextShot;

    [Space(10)]
    [Header("Animations SetUp")]
    public Animation anim;
    public AnimationClip reloadClip;
    public AnimationClip shootClip;
    public AnimationClip startClip;

    [Space(10)]
    [Header("Camera References")]
    public Transform cameraTransform;

    [Space(10)]
    [Header("Hit Effects")]
    public GameObject concreteHitEffectPrefab;
    public GameObject playerHitEffectPrefab;
    public Transform shootPointeffectPrefab;
    public GameObject shootPointLightPrefab;
    public PhotonPlayerSoundsManager photonPlayerSoundsManager;
    public byte shootSoundIndex = 0; 

    [Space(10)]
    [Header("Ammo Setup")]
    public int magSize = 30;
    public int currentAmmoinMag = 30;
    public TextMeshProUGUI ammoText;

    [Space(10)]
    [Header("Hit and Kills Manager")]
    public PlayerHitAndKillsManager playerHitAndKillsManager;

    [Header("Scoping Settings")]
    public ScopeManager scopeManager;
    public bool isScopedWeapon = false;
    public SkinnedMeshRenderer[] meshRenderers;
    

    private bool isScoped = false;


    void Awake()
    {
        Instance = this;
    }

    void Start()
    {

        UpdateAmmoUI();

        SetScopeState(false);

        anim.clip = startClip;
        anim.Stop();

    }
    void Update()
    {
        bool blockInput = (ChatManager.Instance != null && ChatManager.Instance.IsChatInputActive)
            || (PlayerSetup.Instance != null && PlayerSetup.Instance.IsGameBlocked);

        if (blockInput)
        {
            return;
        }

        timeUntilAllowNextShot = Mathf.Max(0f, timeUntilAllowNextShot - Time.deltaTime);

        if (Input.GetButton("Fire1") && timeUntilAllowNextShot <= 0f && currentAmmoinMag > 0 && !IsPlayingReloadAnimation())
        {
            HitscanShoot();
            timeUntilAllowNextShot = 1f / fireRate;
        }

        if (Input.GetKeyDown(KeyCode.R) && currentAmmoinMag < magSize)
        {
            Reload();
        }

        SetScopeState(isScopedWeapon && Input.GetButton("Aim"));
    }

    private void SetScopeState(bool _isScoped)
    {
        scopeManager.SetScopeState(_isScoped);
        
        isScoped = _isScoped;

        foreach (var _renderer in meshRenderers)
        {
            _renderer.enabled = !_isScoped;
        }
    }

    private bool IsPlayingReloadAnimation()
    {
        return  anim.isPlaying && anim.clip == reloadClip;
    }

    private void Reload()
    {
        anim.clip = reloadClip;
        anim.Stop();
        anim.Play();
        currentAmmoinMag = magSize;
        UpdateAmmoUI();
    }

    public void UpdateAmmoUI()
    {
        ammoText.text = $"{currentAmmoinMag}/{magSize}";
    }

    [PunRPC]
    void HitscanShoot()
    {
        anim.clip = shootClip;
        anim.Stop();
        anim.Play();
        currentAmmoinMag--;
        UpdateAmmoUI();

        photonPlayerSoundsManager.photonView.RPC("RPC_PlayShootSound", RpcTarget.All, shootSoundIndex);

        GameObject shootPointEffect = Instantiate(shootPointLightPrefab, shootPointeffectPrefab.position, shootPointeffectPrefab.rotation);
        shootPointEffect.transform.SetParent(shootPointeffectPrefab);
        Destroy(shootPointEffect, 0.3f);

        for (int i = 0; i < pelletsCount; i++)
        {
            float _spreadToUse = isScoped ? spreadWhileScoped : spread;

            Vector3 forwardDirection = cameraTransform.forward; 

            Vector3 randomSpread = cameraTransform.right * UnityEngine.Random.Range(-_spreadToUse, +_spreadToUse) + 
                                cameraTransform.up * UnityEngine.Random.Range(-_spreadToUse, _spreadToUse);

            Vector3 finalDirection = forwardDirection + randomSpread;

            finalDirection.Normalize();

            Ray ray = new Ray(cameraTransform.position, finalDirection);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, hitscanDistance))
            {
                Quaternion hitRotation = Quaternion.LookRotation(hit.normal);


                if (hit.transform.gameObject.CompareTag("Player"))
                {
                    hit.transform.gameObject.GetComponent<PhotonView>().RPC("RPC_TakeDamage", RpcTarget.AllBuffered, damagePerShot);
                    PhotonNetwork.Instantiate(playerHitEffectPrefab.name, hit.point, hitRotation);

                    if (hit.transform.GetComponent<PlayerHealth>().health <= 0)
                    {
                        playerHitAndKillsManager.GetKill(hit.transform.GetComponent<PhotonView>().Owner.NickName);
                    }
                    else
                    {
                        playerHitAndKillsManager.GetHit(damagePerShot);
                    }
                }
                else
                {
                    PhotonNetwork.Instantiate(concreteHitEffectPrefab.name, hit.point, hitRotation);
                }
            }
        }
    }
}
