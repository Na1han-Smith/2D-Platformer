using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickUp : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Check if the player entered the tigger...
        if (collision.gameObject.name == "Player")
        {
            Destroy(gameObject);
        }
    }
}
