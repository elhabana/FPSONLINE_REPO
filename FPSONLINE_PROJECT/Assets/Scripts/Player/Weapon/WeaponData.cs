using UnityEngine;

[CreateAssetMenu(fileName = "WeaponData", menuName = "FPS Online/Weapon Data")]
public class WeaponData : ScriptableObject
{
    [Header("Combat")]
    public float fireRate = 10f;
    public int damagePerShot = 25;
    public float hitscanDistance = 150f;
    public float spread = 0.02f;
    public float spreadWhileScoped = 0f;
    public int pelletsCount = 1;
    public int magSize = 30;

    [Header("Recoil")]
    public bool holdRecoilWhileFiring = false;
    public float verticalRecoil = 0.65f;
    public float horizontalRecoil = 0.2f;
    public float recoilRandomness = 0.15f;
    public float scopedRecoilMultiplier = 0.65f;
    public float cameraRecoilReturnSpeed = 12f;
    public float cameraRecoilFollowSpeed = 18f;
    public float visualRecoilReturnSpeed = 10f;
    public float visualRecoilFollowSpeed = 20f;
    public Vector3 recoilPositionKick = new Vector3(0f, 0f, -0.08f);
    public Vector3 recoilRotationKick = new Vector3(-4f, 1.5f, 0.5f);
}
