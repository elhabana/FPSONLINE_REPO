using Photon.Pun;
using UnityEngine;

public class WeaponSwitcher : MonoBehaviour
{
    private int selectedWeapon;
    public PhotonView tpWeaponManager;

    private float timeUntilAllowSelectNextWeapon;
    private int previoslySelectedWeapon = -1;

    void Update()
    {
        if (!tpWeaponManager.IsMine)
        {
            return;
        }

        timeUntilAllowSelectNextWeapon = Mathf.Max(0, timeUntilAllowSelectNextWeapon - Time.deltaTime);

        if (Input.GetKeyDown(KeyCode.Alpha1)) selectedWeapon = 0;
        if (Input.GetKeyDown(KeyCode.Alpha2)) selectedWeapon = 1;
        if (Input.GetKeyDown(KeyCode.Alpha3)) selectedWeapon = 2;
        if (Input.GetKeyDown(KeyCode.Alpha4)) selectedWeapon = 3;
        if (Input.GetKeyDown(KeyCode.Alpha5)) selectedWeapon = 4;
        if (Input.GetKeyDown(KeyCode.Alpha6)) selectedWeapon = 5;

        if (Input.GetAxis("Mouse ScrollWheel") > 0 && timeUntilAllowSelectNextWeapon <= 0)
        {
            timeUntilAllowSelectNextWeapon = 0.1f;

            if (selectedWeapon >= transform.childCount - 1)
            {
                selectedWeapon = 0;
            }
            else
            {
                selectedWeapon += 1;
            }
        }

        if (Input.GetAxis("Mouse ScrollWheel") < 0 && timeUntilAllowSelectNextWeapon <= 0)
        {
            timeUntilAllowSelectNextWeapon = 0.1f;

            if (selectedWeapon <= 0)
            {
                selectedWeapon = transform.childCount - 1;
            }
            else
            {
                selectedWeapon -= 1;
            }
        }

        SelectedWeapon();
    }

    void SelectedWeapon()
    {
        selectedWeapon = Mathf.Clamp(selectedWeapon, 0, transform.childCount - 1);

        for (int i = 0; i < transform.childCount; ++i)
        {
            transform.GetChild(i).gameObject.SetActive(i == selectedWeapon);
        }

        Weapon currentWeapon = transform.GetChild(selectedWeapon).GetComponent<Weapon>();
        if (currentWeapon != null)
        {
            currentWeapon.UpdateAmmoUI();
        }

        if (selectedWeapon != previoslySelectedWeapon)
        {
            tpWeaponManager.RPC("RPC_SetTPWeapon", RpcTarget.All, (byte)selectedWeapon);
        }

        previoslySelectedWeapon = selectedWeapon;
    }
}
