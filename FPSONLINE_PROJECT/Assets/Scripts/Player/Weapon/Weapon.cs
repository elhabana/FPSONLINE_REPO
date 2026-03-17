using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using TMPro;
using UnityEngine.UI;
using System;
using System.Linq;


public class Weapon : MonoBehaviourPun
{
    [Header("Weapon Stats")]
    public float fireRate = 15f;
    public int damagePerShot = 25;
    public float hitscanDistance = 150f;
    private float timeUntilAllowNextShot;



    [Space(10)]
    [Header("Animations SetUp")]
    public Animation anim;
    public AnimationClip reloadClip;
    public AnimationClip shootClip;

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

    void Start()
    {
        UpdateAmmoUI();
    }
    void Update()
    {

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

    private void UpdateAmmoUI()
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

        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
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
                    playerHitAndKillsManager.GetKill();
                }
                else
                {
                    playerHitAndKillsManager.GetHit();
                }
            }
            else
            {
                PhotonNetwork.Instantiate(concreteHitEffectPrefab.name, hit.point, hitRotation);
            }

        }
    }
}
