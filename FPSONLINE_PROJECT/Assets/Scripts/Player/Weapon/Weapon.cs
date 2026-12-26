using Photon.Pun;
using TMPro;
using UnityEngine;

public class Weapon : MonoBehaviourPun
{
    public static Weapon Instance;

    [Header("Weapon Data")]
    public WeaponData weaponData;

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
    public int currentAmmoinMag;
    public TextMeshProUGUI ammoText;

    [Space(10)]
    [Header("Hit and Kills Manager")]
    public PlayerHitAndKillsManager playerHitAndKillsManager;

    [Header("Scoping Settings")]
    public ScopeManager scopeManager;
    public bool isScopedWeapon = false;
    public SkinnedMeshRenderer[] meshRenderers;

    private float timeUntilAllowNextShot;
    private bool isScoped;
    private bool hasValidWeaponData;
    private bool recoilProfileApplied;

    private float FireRate => weaponData.fireRate;
    private int DamagePerShot => weaponData.damagePerShot;
    private float HitscanDistance => weaponData.hitscanDistance;
    private float Spread => weaponData.spread;
    private float SpreadWhileScoped => weaponData.spreadWhileScoped;
    private int PelletsCount => weaponData.pelletsCount;
    private int MagSize => weaponData.magSize;
    private float VerticalRecoil => weaponData.verticalRecoil;
    private float HorizontalRecoil => weaponData.horizontalRecoil;
    private float RecoilRandomness => weaponData.recoilRandomness;
    private float ScopedRecoilMultiplier => weaponData.scopedRecoilMultiplier;
    private Vector3 RecoilPositionKick => weaponData.recoilPositionKick;
    private Vector3 RecoilRotationKick => weaponData.recoilRotationKick;
    private bool HoldRecoilWhileFiring => weaponData.holdRecoilWhileFiring;
    private float CameraRecoilReturnSpeed => weaponData.cameraRecoilReturnSpeed;
    private float CameraRecoilFollowSpeed => weaponData.cameraRecoilFollowSpeed;
    private float VisualRecoilReturnSpeed => weaponData.visualRecoilReturnSpeed;
    private float VisualRecoilFollowSpeed => weaponData.visualRecoilFollowSpeed;

    void Awake()
    {
        if (photonView.IsMine)
        {
            Instance = this;
        }
    }

    void Start()
    {
        hasValidWeaponData = ValidateWeaponData();
        if (!hasValidWeaponData)
        {
            enabled = false;
            return;
        }

        currentAmmoinMag = MagSize;
        UpdateAmmoUI();
        SetScopeState(false);
        ApplyRecoilProfile();

        anim.clip = startClip;
        anim.Stop();
    }

    void OnEnable()
    {
        if (!hasValidWeaponData)
        {
            hasValidWeaponData = ValidateWeaponData();
        }

        if (hasValidWeaponData)
        {
            UpdateAmmoUI();
            ApplyRecoilProfile();
        }

        if (PlayerSetup.Instance != null && PlayerSetup.Instance.sway != null)
        {
            PlayerSetup.Instance.sway.SetRecoilHeld(false);
        }
    }

    void OnDisable()
    {
        recoilProfileApplied = false;

        if (PlayerSetup.Instance != null && PlayerSetup.Instance.sway != null)
        {
            PlayerSetup.Instance.sway.SetRecoilHeld(false);
        }
    }

    void Update()
    {
        if (!photonView.IsMine || !hasValidWeaponData)
        {
            return;
        }

        if (!recoilProfileApplied)
        {
            ApplyRecoilProfile();
        }

        bool blockInput = (ChatManager.Instance != null && ChatManager.Instance.IsChatInputActive)
            || (PlayerSetup.Instance != null && PlayerSetup.Instance.IsGameBlocked);

        UpdateRecoilHoldState(blockInput);

        if (blockInput)
        {
            return;
        }

        timeUntilAllowNextShot = Mathf.Max(0f, timeUntilAllowNextShot - Time.deltaTime);

        if (Input.GetButton("Fire1") && timeUntilAllowNextShot <= 0f && currentAmmoinMag > 0 && !IsPlayingReloadAnimation())
        {
            HitscanShoot();
            timeUntilAllowNextShot = 1f / FireRate;
        }

        if (Input.GetKeyDown(KeyCode.R) && currentAmmoinMag < MagSize)
        {
            Reload();
        }

        SetScopeState(isScopedWeapon && Input.GetButton("Aim"));
    }

    private void UpdateRecoilHoldState(bool blockInput)
    {
        if (PlayerSetup.Instance == null || PlayerSetup.Instance.sway == null || !hasValidWeaponData)
        {
            return;
        }

        bool shouldHoldRecoil = !blockInput
            && HoldRecoilWhileFiring
            && Input.GetButton("Fire1")
            && currentAmmoinMag > 0
            && !IsPlayingReloadAnimation();

        PlayerSetup.Instance.sway.SetRecoilHeld(shouldHoldRecoil);
    }

    private void ApplyRecoilProfile()
    {
        if (!photonView.IsMine || !hasValidWeaponData)
        {
            return;
        }

        bool appliedAnyProfile = false;

        if (MouseLook.instance != null)
        {
            MouseLook.instance.ConfigureRecoil(CameraRecoilReturnSpeed, CameraRecoilFollowSpeed);
            appliedAnyProfile = true;
        }

        if (PlayerSetup.Instance != null && PlayerSetup.Instance.sway != null)
        {
            PlayerSetup.Instance.sway.ConfigureRecoil(VisualRecoilReturnSpeed, VisualRecoilFollowSpeed);
            appliedAnyProfile = true;
        }

        recoilProfileApplied = appliedAnyProfile;
    }

    private bool ValidateWeaponData()
    {
        if (weaponData != null)
        {
            return true;
        }

        Debug.LogError($"WeaponData missing on weapon '{name}'. Assign a WeaponData asset in the inspector.", this);
        return false;
    }

    private void SetScopeState(bool scoped)
    {
        scopeManager.SetScopeState(scoped);
        isScoped = scoped;

        foreach (var rendererItem in meshRenderers)
        {
            rendererItem.enabled = !isScoped;
        }
    }

    private bool IsPlayingReloadAnimation()
    {
        return anim.isPlaying && anim.clip == reloadClip;
    }

    private void Reload()
    {
        anim.clip = reloadClip;
        anim.Stop();
        anim.Play();
        currentAmmoinMag = MagSize;
        UpdateAmmoUI();
    }

    public void UpdateAmmoUI()
    {
        if (ammoText == null || !hasValidWeaponData)
        {
            return;
        }

        ammoText.text = $"{currentAmmoinMag}/{MagSize}";
    }

    void HitscanShoot()
    {
        anim.clip = shootClip;
        anim.Stop();
        anim.Play();
        currentAmmoinMag--;
        UpdateAmmoUI();
        ApplyLocalRecoil();

        photonPlayerSoundsManager.photonView.RPC("RPC_PlayShootSound", RpcTarget.All, shootSoundIndex);

        GameObject shootPointEffect = Instantiate(shootPointLightPrefab, shootPointeffectPrefab.position, shootPointeffectPrefab.rotation);
        shootPointEffect.transform.SetParent(shootPointeffectPrefab);
        Destroy(shootPointEffect, 0.3f);

        for (int i = 0; i < PelletsCount; i++)
        {
            float spreadToUse = isScoped ? SpreadWhileScoped : Spread;
            Vector3 randomSpread = cameraTransform.right * Random.Range(-spreadToUse, spreadToUse)
                + cameraTransform.up * Random.Range(-spreadToUse, spreadToUse);

            Vector3 finalDirection = (cameraTransform.forward + randomSpread).normalized;
            Ray ray = new Ray(cameraTransform.position, finalDirection);

            if (!Physics.Raycast(ray, out RaycastHit hit, HitscanDistance))
            {
                continue;
            }

            Quaternion hitRotation = Quaternion.LookRotation(hit.normal);

            if (hit.transform.gameObject.CompareTag("Player"))
            {
                PhotonView hitPhotonView = hit.transform.gameObject.GetComponent<PhotonView>();
                PlayerHealth hitPlayerHealth = hit.transform.GetComponent<PlayerHealth>();

                if (hitPhotonView == null || hitPlayerHealth == null || hitPhotonView.Owner == null)
                {
                    continue;
                }

                hitPhotonView.RPC("RPC_TakeDamage", hitPhotonView.Owner, DamagePerShot, PhotonNetwork.LocalPlayer.ActorNumber);
                PhotonNetwork.Instantiate(playerHitEffectPrefab.name, hit.point, hitRotation);
                playerHitAndKillsManager.GetHit(DamagePerShot);
            }
            else
            {
                PhotonNetwork.Instantiate(concreteHitEffectPrefab.name, hit.point, hitRotation);
            }
        }
    }

    private void ApplyLocalRecoil()
    {
        float recoilMultiplier = isScoped ? ScopedRecoilMultiplier : 1f;
        float randomPitch = VerticalRecoil + Random.Range(0f, RecoilRandomness);
        float randomYaw = Random.Range(-HorizontalRecoil, HorizontalRecoil) + Random.Range(-RecoilRandomness, RecoilRandomness);

        if (MouseLook.instance != null)
        {
            MouseLook.instance.ApplyRecoil(randomPitch * recoilMultiplier, randomYaw * recoilMultiplier);
        }

        if (PlayerSetup.Instance != null && PlayerSetup.Instance.sway != null)
        {
            PlayerSetup.Instance.sway.ApplyRecoil(RecoilPositionKick * recoilMultiplier, RecoilRotationKick * recoilMultiplier);
        }
    }
}
