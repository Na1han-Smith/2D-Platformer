using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RespawnPlayer : MonoBehaviour
{
    public Transform respawnPoint;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Check if the player entered the tigger...
        if(collision.gameObject.name == "Player")
        {
            // Respawn player to respawn osint position
            collision.gameObject.transform.position = respawnPoint.position;
        }
    }
}
