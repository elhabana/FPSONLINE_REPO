using UnityEngine;
using System.Collections;
using Photon.Realtime;
using System.Collections.Generic;
using Photon.Pun;
using TMPro.Examples;
using TMPro;

public class RoomItemButton : MonoBehaviour
{
    public string RoomName;

    public void OnButtonPressed()
    {
        RoomList.Instance.JoinRoomByName(RoomName);
    }
}
