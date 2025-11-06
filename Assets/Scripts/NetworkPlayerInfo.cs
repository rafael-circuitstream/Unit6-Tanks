using UnityEngine;
using Unity.Netcode;
using UnityEngine.UI;
using Unity.Collections;
using TMPro;
public class NetworkPlayerInfo : NetworkBehaviour
{
    public NetworkVariable<int> health = new NetworkVariable<int>
        (
        readPerm: NetworkVariableReadPermission.Everyone, writePerm: NetworkVariableWritePermission.Server
        );

    public NetworkVariable<FixedString32Bytes> nickname = new NetworkVariable<FixedString32Bytes>
        (
        readPerm: NetworkVariableReadPermission.Everyone, writePerm: NetworkVariableWritePermission.Owner
        );

    public int maxHealth;
    [SerializeField] private Slider healthSlider;
    [SerializeField] private TextMeshProUGUI nicknameText;
    [SerializeField] private NetworkPlayer networkPlayer;
    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        if(IsLocalPlayer && IsOwner)
        {
            nickname.Value = FindAnyObjectByType<UIMultiplayerMenu>().GetNicknameInput();
        }

        if(IsServer)
        {
            health.Value = maxHealth;
        }

        health.OnValueChanged += UpdateHealthDisplay;
        nickname.OnValueChanged += UpdateNickNameDisplay;

        UpdateHealthDisplay(0, health.Value);
        UpdateNickNameDisplay("", nickname.Value);
    }

    private void UpdateNickNameDisplay(FixedString32Bytes oldValue, FixedString32Bytes newValue)
    {
        nicknameText.text = newValue.ConvertToString();
    }

    private void UpdateHealthDisplay(int oldValue, int newValue)
    {
        healthSlider.value = newValue;
    }

    public void DecreaseHealth() //BEING EXECUTED BY THE SERVER
    {
        health.Value--;
        if(health.Value <= 0)
        {
            networkPlayer.KillPlayer();
        }
    }
}
