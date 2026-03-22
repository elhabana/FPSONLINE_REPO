using UnityEngine;
using Photon.Pun;
using Photon.Realtime;


public class RoomManager : MonoBehaviourPunCallbacks
{
    public static RoomManager Instance;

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
        PhotonNetwork.JoinRoom(roomNameToJoin);
    }

    public void ChangeName(string _name)
    {
        currentName = _name;
    }

    
    public void JoinRoomButtonPressed()
    {
        Debug.Log(currentName + " está conectado con el servidor de Photon...");
        PhotonNetwork.JoinOrCreateRoom(roomNameToJoin,null,null);
    }

    public override void OnJoinedRoom()
    {
    
        Debug.Log(currentName + " entró a la sala...");
        Transform spawn = spawnPoints[Random.Range(0, spawnPoints.Length)];
        PhotonNetwork.Instantiate(player.name, spawn.position, Quaternion.identity);
        roomCamera.SetActive(false);
        PhotonNetwork.LocalPlayer.NickName = currentName;
    }

    public override void OnDisconnected(DisconnectCause cause)
    {
        Debug.Log(currentName + " salió por : " + cause);
    }

    public void RespawnPlayer()
    {

        Transform spawn = spawnPoints[Random.Range(0, spawnPoints.Length)];
        GameObject _player = PhotonNetwork.Instantiate(player.name, spawn.position, Quaternion.identity);
        
    }
}
