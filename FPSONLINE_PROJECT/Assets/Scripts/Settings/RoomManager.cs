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

    void Start()
    {
        // 0- Elegir un nombre de usuario.

        // 2- Nos unimos a una sala (mira todas las salas disponibles)
        
        // 3- Nos unimos a una partida (si no hay ninguna, se crea una nueva)

        // 4- Añadimos al jugador en la escena (cuando ya estamos dentro de la partida)
    }
    

    public void ChangeName(string _name)
    {
        currentName = _name;
    }

    public void ConnectToServer()
    {
        Debug.Log(currentName + " está conectado con el servidor de Photon...");
        PhotonNetwork.ConnectUsingSettings();
    }

    public override void OnConnectedToMaster()
    {
        Debug.Log(currentName + " entró al servidor de Photon...");
        PhotonNetwork.JoinLobby();
    }
    
    public override void OnJoinedLobby()
    {
        Debug.Log(currentName + " entró al lobby...");
        PhotonNetwork.JoinOrCreateRoom(roomCode, null, null);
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

    public void WelcomeToLobby()
    {
        
        if (photonView.IsMine)
        {
            roomCamera.SetActive(true);
            PhotonNetwork.Destroy(gameObject);

        }
    }

}
