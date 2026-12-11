using UnityEngine;

public class LevelController : MonoBehaviour
{
    public static LevelController instance;
    public Transform respawnPoint;
    public GameObject playerPrfab;

    private void Awake()
    {
        instance = this;
    }

   public void Respawn()
    {
        Instantiate(playerPrfab, respawnPoint.position, Quaternion.identity);
        
    }
}
