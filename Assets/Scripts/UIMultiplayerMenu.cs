using UnityEngine;
using Unity.Netcode;
using TMPro;
using System;

public class UIMultiplayerMenu : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI chatMessage;
    [SerializeField] private TMP_InputField messageInputField;
    [SerializeField] private TMP_InputField nicknameInputField;

    public Action<string> OnMessageSent;
    private ChatManager chatManager;

    private void Awake()
    {
        messageInputField.interactable = false;
    }

    private void TryLinkChatManager()
    {
        if (chatManager == null)
        {
            chatManager = FindAnyObjectByType<ChatManager>();
            chatManager.OnReceiveMessage += ReceiveMessageFromChat;
        }
    }

    public void StartHostButton()
    {
        NetworkManager.Singleton.StartHost();
        //TryLinkChatManager();

        messageInputField.interactable = true;
    }

    public void StartClientButton()
    {
        NetworkManager.Singleton.StartClient();
        //TryLinkChatManager();

        messageInputField.interactable = true;
    }

    public void SendMessageToChat()
    {
        //TryLinkChatManager();

        string messageToSend = messageInputField.text;
        OnMessageSent.Invoke(messageToSend);
        messageInputField.text = "";
    }
    public void ReceiveMessageFromChat(string msgParam)
    {
        chatMessage.text += msgParam + "\n";
    }

    public string GetNicknameInput()
    {
        return nicknameInputField.text;
    }
}
