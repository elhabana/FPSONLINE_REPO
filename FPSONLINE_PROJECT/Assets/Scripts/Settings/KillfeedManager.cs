using Photon.Pun;
using Photon.Pun.UtilityScripts;
using System.Collections;
using TMPro;
using UnityEngine;

public class KillfeedManager : MonoBehaviourPun
{
    public static KillfeedManager Instance;

    [Header("UI")]
    public GameObject killfeedItemPrefab;
    public Transform killfeedItemParent;

    void Awake()
    {
        Instance = this;
    }

    [PunRPC]
    public void RPC_RegisterKill(string victimName)
    {
        PhotonNetwork.LocalPlayer.AddScore(100);
        LocalPlayerKDManager.Instance?.GetKill();
    }

    [PunRPC]
    public void RPC_GetKill(string killer, string victim)
    {
        GameObject item = Instantiate(killfeedItemPrefab, killfeedItemParent);
        item.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = $"<color=blue>{killer}</color> killed <color=red>{victim}</color>";
        StartCoroutine(DelayedEnableKillfeedItem(item.transform.GetChild(0).gameObject));
        Destroy(item, 2f);
    }

    IEnumerator DelayedEnableKillfeedItem(GameObject itemText)
    {
        itemText.gameObject.SetActive(false);
        yield return null;
        itemText.gameObject.SetActive(true);
    }
}
