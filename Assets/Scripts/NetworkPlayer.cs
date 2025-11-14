using UnityEngine;
using Unity.Netcode;

public class NetworkPlayer : NetworkBehaviour
{
    [SerializeField] private NetworkPlayerInfo networkPlayerInfo;

    [Header("Movement")]
    [SerializeField] private float moveSpeed;
    [SerializeField] private float rotateSpeed;
    [SerializeField] private Rigidbody rigidBodyReference;

    [Header("Shooting")]
    [SerializeField] private NetworkBullet tankProjectile;
    [SerializeField] private Transform weaponTip;
    [SerializeField] private float bulletSpeed;

    private float forwardValue;
    private float rotateValue;

    private void Start()
    {
        
    }

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        
        if(IsLocalPlayer)
        {
            Debug.Log("Initializing Inputs and Variables");

            Transform spawnPoint = FindAnyObjectByType<NetworkSpawnSystem>().GetRandomSpawnPoint();
            transform.position = spawnPoint.position;
        }


        Debug.Log("Player " + OwnerClientId + "Spawned");

    }

    
    // Update is called once per frame
    void Update()
    {
        if(IsLocalPlayer)
        {
            forwardValue = Input.GetAxisRaw("Vertical");
            rotateValue = Input.GetAxisRaw("Horizontal");

            if(Input.GetKeyDown(KeyCode.Space))
            {
                ShootProjectile();
            }
        }

    }

    private void FixedUpdate()
    {

        if(IsLocalPlayer)
        {
            rigidBodyReference.AddForce(transform.forward * moveSpeed * forwardValue);
            rigidBodyReference.AddTorque(Vector3.up * rotateSpeed * rotateValue);
        }

    }

    private void ShootProjectile()
    {
        NetworkBullet clonedBullet = Instantiate(tankProjectile, weaponTip.position, weaponTip.rotation);
        clonedBullet.NetworkObject.Spawn();
        clonedBullet.ApplyBulletForce(bulletSpeed);
        
    }


    public void KillPlayer() //BEING EXECUTED BY THE SERVER
    {
        //SPAWN EFFECT (OPTIONAL)
        NetworkObject.Despawn(false);

        gameObject.SetActive(false);
        Invoke("RespawnPlayer", 4f);
    }


    public void RespawnPlayer() //BEING EXECUTED BY THE SERVER
    {
        gameObject.SetActive(true);
        Transform spawnPoint = FindAnyObjectByType<NetworkSpawnSystem>().GetRandomSpawnPoint();
        transform.position = spawnPoint.position;

        networkPlayerInfo.health.Value = networkPlayerInfo.maxHealth;
        
        NetworkObject.SpawnAsPlayerObject(OwnerClientId);

    }


}
