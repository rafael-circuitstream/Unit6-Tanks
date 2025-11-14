using UnityEngine;
using Unity.Netcode;

public class NetworkBullet : NetworkBehaviour
{
    [SerializeField] private Rigidbody bulletRigidbody;

    public void ApplyBulletForce(float force)
    {
        bulletRigidbody.AddForce(transform.forward * force);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(IsSpawned && HasAuthority)
        {
            NetworkObject.Despawn();

            if(collision.collider.CompareTag("Player"))
            {
                //Decrease health
                NetworkPlayerInfo playerInfo = collision.collider.GetComponent<NetworkPlayerInfo>();
                playerInfo.DecreaseHealthRPC();
            }
        }
    }
}
