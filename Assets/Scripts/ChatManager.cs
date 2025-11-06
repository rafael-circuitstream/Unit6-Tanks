using UnityEngine;
using Unity.Netcode;
using System;
public class ChatManager : NetworkBehaviour
{
    public Action<string> OnReceiveMessage;

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        FindAnyObjectByType<UIMultiplayerMenu>().OnMessageSent += ReceiveMessageChat;
    }


    private void ReceiveMessageChat(string chatMessage)
    {
        ReceiveChatMessageRPC(chatMessage);
    }

    [Rpc(SendTo.Everyone)]
    public void ReceiveChatMessageRPC(string chatMessage, RpcParams rpcParams = default)
    {
        Debug.Log("Received message... Displaying in the chat");
        
        chatMessage = rpcParams.Receive.SenderClientId.ToString() + ": " + chatMessage;
        
        OnReceiveMessage.Invoke(chatMessage);
        //FindAnyObjectByType<UIMultiplayerMenu>().ReceiveMessageFromChat(chatMessage);
       
    }
}
