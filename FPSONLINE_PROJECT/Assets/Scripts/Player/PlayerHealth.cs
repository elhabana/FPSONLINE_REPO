using UnityEngine;
using Photon.Pun;

public class PlayerHealth : MonoBehaviour
{
    
    public int health = 100;

    [PunRPC]

    public void RPC_TakeDamage(int _damage)
    {
        health = Mathf.Max(0, health -= _damage);
    }

}
