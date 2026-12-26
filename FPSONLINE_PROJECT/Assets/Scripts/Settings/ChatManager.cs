using Photon.Pun;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ChatManager : MonoBehaviourPun
{
    public static ChatManager Instance;
    public TextMeshProUGUI chatText;
    public TMP_InputField inputField;
    public GameObject Chat;

    private bool isInputFieldToggled;
    public bool IsChatInputActive => isInputFieldToggled;

    private Color normalColor = Color.white;
    private Color activeColor = Color.cyan;
    private float colorTransitionSpeed = 5f;

    private Vector3 normalScale = Vector3.one;
    private Vector3 activeScale = new Vector3(1.1f, 1.1f, 1f);
    private float scaleTransitionSpeed = 5f;

    private Color normalPlaceholderColor = new Color(0.5f, 0.5f, 0.5f, 0.5f);
    private Color activePlaceholderColor = new Color(0, 1, 1, 0.3f);

    private struct MessageData
    {
        public string playerName;
        public string chatMessage;
        public float timestamp;
    }

    private List<MessageData> messages = new List<MessageData>();
    private float messageLifetime = 15f;
    private float fadeDuration = 2f;

    void Awake()
    {
        Instance = this;

        if (Chat != null)
        {
            Chat.SetActive(false);
        }
    }

    public void SetChatVisible(bool isVisible)
    {
        if (Chat == null)
        {
            return;
        }

        if (!isVisible && isInputFieldToggled)
        {
            SetChatInputActive(false);
        }

        Chat.SetActive(isVisible);
    }

    private void SetChatInputActive(bool active)
    {
        if (Chat == null || !Chat.activeSelf)
        {
            active = false;
        }

        isInputFieldToggled = active;

        if (active)
        {
            inputField.Select();
            inputField.ActivateInputField();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            if (MouseLook.instance != null)
            {
                MouseLook.instance.enabled = false;
            }
        }
        else
        {
            UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            if (MouseLook.instance != null && (PlayerSetup.Instance == null || !PlayerSetup.Instance.IsGameBlocked))
            {
                MouseLook.instance.enabled = true;
            }
        }
    }

    void Update()
    {
        bool isChatVisible = Chat != null && Chat.activeSelf;

        if (!isChatVisible)
        {
            if (isInputFieldToggled)
            {
                SetChatInputActive(false);
            }

            return;
        }

        Color targetColor = isInputFieldToggled ? activeColor : normalColor;
        inputField.image.color = Color.Lerp(inputField.image.color, targetColor, Time.deltaTime * colorTransitionSpeed);

        Vector3 targetScale = isInputFieldToggled ? activeScale : normalScale;
        inputField.transform.localScale = Vector3.Lerp(inputField.transform.localScale, targetScale, Time.deltaTime * scaleTransitionSpeed);

        Color targetPlaceholderColor = isInputFieldToggled ? activePlaceholderColor : normalPlaceholderColor;
        if (inputField.placeholder != null)
        {
            TextMeshProUGUI placeholderText = inputField.placeholder.GetComponent<TextMeshProUGUI>();
            if (placeholderText != null)
            {
                placeholderText.color = Color.Lerp(placeholderText.color, targetPlaceholderColor, Time.deltaTime * colorTransitionSpeed);
            }
        }

        messages.RemoveAll(msg => Time.time - msg.timestamp > messageLifetime);

        List<string> activeMessages = new List<string>();
        foreach (var msg in messages)
        {
            float timeElapsed = Time.time - msg.timestamp;
            float alpha = 1f;
            if (timeElapsed > messageLifetime - fadeDuration)
            {
                alpha = Mathf.Clamp01((messageLifetime - timeElapsed) / fadeDuration);
            }

            int alphaByte = (int)(alpha * 255);
            string colorTag = $"<color=#FFFFFF{alphaByte:X2}>";
            activeMessages.Add(colorTag + $"{msg.playerName}: {msg.chatMessage}" + "</color>");
        }

        chatText.text = string.Join("\n", activeMessages);

        if (Input.GetKeyDown(KeyCode.T))
        {
            SetChatInputActive(!isInputFieldToggled);
        }

        if (Input.GetKeyDown(KeyCode.Escape) && isInputFieldToggled)
        {
            SetChatInputActive(false);
        }

        bool isReturnButtonDown = Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter);
        if (isReturnButtonDown && isInputFieldToggled && !string.IsNullOrWhiteSpace(inputField.text))
        {
            photonView.RPC("RPC_LocalPlayerSentChatMessage", RpcTarget.All, PhotonNetwork.LocalPlayer.NickName, inputField.text);
            inputField.text = "";
            SetChatInputActive(false);
        }
    }

    [PunRPC]
    public void RPC_LocalPlayerSentChatMessage(string playerName, string chatMessage)
    {
        messages.Add(new MessageData { playerName = playerName, chatMessage = chatMessage, timestamp = Time.time });
    }
}
