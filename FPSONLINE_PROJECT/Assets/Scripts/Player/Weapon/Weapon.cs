using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using TMPro;
using UnityEngine.UI;
using System;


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

    void Update()
    {

        timeUntilAllowNextShot = Mathf.Max(0f, timeUntilAllowNextShot - Time.deltaTime);

        if (Input.GetButton("Fire1") && timeUntilAllowNextShot <= 0f)
        {
            HitscanShoot();
            timeUntilAllowNextShot = 1f / fireRate;
        }

    }

    [PunRPC]
    void HitscanShoot()
    {
        anim.clip = shootClip;
        anim.Stop();
        anim.Play();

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
                hit.transform.gameObject.GetComponent<PhotonView>().RPC("RPC_TakeDamage", RpcTarget.All, damagePerShot);
                PhotonNetwork.Instantiate(playerHitEffectPrefab.name, hit.point, hitRotation);

            } 
            else
            {
                PhotonNetwork.Instantiate(concreteHitEffectPrefab.name, hit.point, hitRotation);
            }

        }
    }
}
