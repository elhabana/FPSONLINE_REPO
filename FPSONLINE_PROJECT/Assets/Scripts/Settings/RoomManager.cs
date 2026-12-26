using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

public class RoomManager : MonoBehaviourPunCallbacks
{
    public static RoomManager Instance;
    private const int MaxLobbyInputLength = 10;

    [Header("Room Settings")]
    [Space(10)]
    public string roomCode = "Map1";
    public GameObject roomCamera;
    public string roomNameToJoin = "Room Name";
    public GameObject chat;

    [Header("Player Settings")]
    [Space(10)]
    public GameObject player;
    public Transform[] spawnPoints;
    private string currentName;

    void Awake()
    {
        Instance = this;
    }

    public override void OnConnectedToMaster()
    {
        base.OnConnectedToMaster();
        PhotonNetwork.JoinRoom(ClampLobbyInput(roomNameToJoin));
    }

    public void ChangeName(string nameValue)
    {
        currentName = ClampLobbyInput(nameValue);
    }

    public void JoinRoomButtonPressed()
    {
        roomNameToJoin = ClampLobbyInput(roomNameToJoin);
        Debug.Log(currentName + " esta conectado con el servidor de Photon...");
        PhotonNetwork.LocalPlayer.NickName = currentName;
        PhotonNetwork.JoinOrCreateRoom(roomNameToJoin, null, null);
    }

    public override void OnJoinedRoom()
    {
        Debug.Log(currentName + " entro a la sala...");
        PhotonNetwork.LocalPlayer.NickName = currentName;

        Transform spawn = spawnPoints[Random.Range(0, spawnPoints.Length)];
        PhotonNetwork.Instantiate(player.name, spawn.position, Quaternion.identity);
        roomCamera.SetActive(false);
    }

    public override void OnDisconnected(DisconnectCause cause)
    {
        Debug.Log(currentName + " salio por : " + cause);
    }

    public void RespawnPlayer()
    {
        Transform spawn = spawnPoints[Random.Range(0, spawnPoints.Length)];
        PhotonNetwork.Instantiate(player.name, spawn.position, Quaternion.identity);
    }

    private string ClampLobbyInput(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        return value.Length <= MaxLobbyInputLength
            ? value
            : value.Substring(0, MaxLobbyInputLength);
    }
}
