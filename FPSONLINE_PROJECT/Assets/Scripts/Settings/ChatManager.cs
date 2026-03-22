using UnityEngine;
using TMPro;
using UnityEngine.UI;
using WebSocketSharp;
using Photon.Pun;

public class ChatManager : MonoBehaviourPun
{
    public static ChatManager Instance;
    public TextMeshProUGUI chatText;
    public TMP_InputField inputField;
    public GameObject Chat;
    private bool isInputFieldToggled;
    public bool IsChatInputActive => isInputFieldToggled;

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {

        if (Input.GetKeyDown(KeyCode.T))
        {
            if (!isInputFieldToggled)
            {
                isInputFieldToggled = true;
                inputField.Select();
                inputField.ActivateInputField();
            }
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isInputFieldToggled)
            {
                isInputFieldToggled = false;
                UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);
            }
        }

        bool isReturnButtonDown = Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter);

        if (isReturnButtonDown && isInputFieldToggled && !inputField.text.IsNullOrEmpty())
        {
            photonView.RPC("RPC_LocalPlayerSentChatMessage", RpcTarget.AllBuffered, PhotonNetwork.LocalPlayer.NickName, inputField.text);
            inputField.text = "";
            isInputFieldToggled = false;
            UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);
        }

    }


    [PunRPC]
    public void RPC_LocalPlayerSentChatMessage(string _playerName, string _chatMessage)
    {
        string _messageToAdd = "<b>" + _playerName + ":<b> " + _chatMessage;

        chatText.text = _messageToAdd + "\n" + chatText.text;
    }

}
