using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Photon.Pun;
using System.Collections;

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

    public void RPC_GetKill(string _killer, string _victim)
    {
        GameObject item = Instantiate(killfeedItemPrefab, killfeedItemParent);
        item.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = $"<color=blue>{_killer}</color> killed <color=red>{_victim}</color>";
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
