using UnityEngine;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using TMPro;
using System;
using System.Collections;
using System.Threading.Tasks;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using Unity.Services.Multiplayer;
using System.Collections.Generic;
public class UIMultiplayerMenu : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI chatMessage;
    [SerializeField] private TMP_InputField messageInputField;
    [SerializeField] private TMP_InputField nicknameInputField;
    [SerializeField] private TMP_InputField sessionCodeInputField;

    public Action<string> OnMessageSent;
    private ChatManager chatManager;

    private ISession mySession;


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

    #region RELAY
    public void RelayJoinBtn()
    {
        
    }

    public void RelayCreateBtn()
    {
        
    }


    #endregion


    #region DISTRIBUTED_AUTHORITY

    public void CreateGameButton()
    {
        CreateGameSession();
    }


    public void JoinGameButton()
    {
        JoinGameSession();

        messageInputField.interactable = true;
    }

    public async Task CreateGameSession()
    {
        await UnityServices.InitializeAsync();
        await AuthenticationService.Instance.SignInAnonymouslyAsync();


        SessionOptions sessionOptions = new SessionOptions
        {
            MaxPlayers = 5
        }.WithDistributedAuthorityNetwork();

        mySession = await MultiplayerService.Instance.CreateSessionAsync(sessionOptions);

        sessionCodeInputField.text = mySession.Code;
        sessionCodeInputField.interactable = false;

        TryLinkChatManager();
    }

    public async Task JoinGameSession()
    {

        await UnityServices.InitializeAsync();
        await AuthenticationService.Instance.SignInAnonymouslyAsync();
        
        mySession = await MultiplayerService.Instance.JoinSessionByCodeAsync(sessionCodeInputField.text);
        TryLinkChatManager();

    }

    private void OnDestroy()
    {
        mySession?.LeaveAsync();
        
    }

    #endregion
}