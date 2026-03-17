using UnityEngine;
using Photon.Pun;
using Photon.Realtime;


public class RoomManager : MonoBehaviourPunCallbacks
{

    [Header("Room Settings")]

    [Space(10)]
    public string roomCode = "Map1";
    public GameObject roomCamera;


    [Header("Player Settings")]

    [Space(10)]
    public GameObject player;
    public Transform spawnPoint;


    void Start()
    {
        // 1- Vamos a  conectar al servidor de Photon

        Debug.Log("Conectado al servidor de Photon...");
        PhotonNetwork.ConnectUsingSettings();

        // 2- Nos unimos a una sala (mira todas las salas disponibles)
        
        // 3- Nos unimos a una partida (si no hay ninguna, se crea una nueva)

        // 4- Añadimos al jugador en la escena (cuando ya estamos dentro de la partida)
    }



    public override void OnConnectedToMaster()
    {
        Debug.Log("Entrando a la lobby...");
        PhotonNetwork.JoinLobby();
    }
    
    public override void OnJoinedLobby()
    {
        Debug.Log("Entrando a la sala o creando una nueva...");
        PhotonNetwork.JoinOrCreateRoom(roomCode, null, null);
    }

    public override void OnJoinedRoom()
    {
        Debug.Log("Entramos a la sala...");
        PhotonNetwork.Instantiate(player.name, spawnPoint.position, Quaternion.identity);
        roomCamera.SetActive(false);
    }

    public override void OnDisconnected(DisconnectCause cause)
    {
        Debug.Log(" Desconectado: " + cause);
    }

}
