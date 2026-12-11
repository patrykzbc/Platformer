using System;
using UnityEngine;

public class playerdeath : MonoBehaviour
{
public GameObject player;
   public GameObject respawnPoint;
   
   

   private void OnCollisionEnter2D(Collision2D other)
   {
       if (other.gameObject.tag == ("Player")) 
       {
           player.transform.position = respawnPoint.position; 
       }
   }
}
