using Photon.Pun;
using Photon.Realtime;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class RoomList : MonoBehaviourPunCallbacks
{
    public static RoomList Instance;
    public GameObject roomManagerGameobject;
    public RoomManager roomManager;

    [Header("UI")]
    public GameObject roomListItemPrefab;
    public Transform roomListParent;
    private readonly List<RoomInfo> cachedRoomList = new List<RoomInfo>();

    public void ChangeRoomToCreateName(string roomName)
    {
        roomManager.roomNameToJoin = roomName;
    }

    private void Awake()
    {
        Instance = this;
    }

    IEnumerator Start()
    {
        if (PhotonNetwork.InRoom)
        {
            PhotonNetwork.LeaveRoom();
            PhotonNetwork.Disconnect();
        }

        yield return new WaitUntil(() => !PhotonNetwork.IsConnected);
        PhotonNetwork.ConnectUsingSettings();
    }

    public override void OnConnectedToMaster()
    {
        base.OnConnectedToMaster();
        PhotonNetwork.JoinLobby();
    }

    public override void OnRoomListUpdate(List<RoomInfo> roomList)
    {
        foreach (var room in roomList)
        {
            int existingIndex = cachedRoomList.FindIndex(item => item.Name == room.Name);

            if (room.RemovedFromList)
            {
                if (existingIndex >= 0)
                {
                    cachedRoomList.RemoveAt(existingIndex);
                }

                continue;
            }

            if (existingIndex >= 0)
            {
                cachedRoomList[existingIndex] = room;
            }
            else
            {
                cachedRoomList.Add(room);
            }
        }

        UpdateUI();
    }

    void UpdateUI()
    {
        foreach (Transform roomItem in roomListParent)
        {
            Destroy(roomItem.gameObject);
        }

        foreach (var room in cachedRoomList)
        {
            GameObject roomItem = Instantiate(roomListItemPrefab, roomListParent);
            roomItem.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = room.Name;
            roomItem.transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = room.PlayerCount + "/16";
            roomItem.GetComponent<RoomItemButton>().RoomName = room.Name;
        }
    }

    public void JoinRoomByName(string nameValue)
    {
        roomManager.roomNameToJoin = nameValue;
        roomManagerGameobject.SetActive(true);
        gameObject.SetActive(false);
    }
}
