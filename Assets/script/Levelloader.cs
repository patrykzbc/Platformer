using UnityEngine;
using UnityEngine.SceneManagement;

public class Levelloader : MonoBehaviour
{
    private bool levelLoaded = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !levelLoaded)
        {
            levelLoaded = true;

            Time.timeScale = 1f;

            int nextLevel = SceneManager.GetActiveScene().buildIndex + 1;

            if (nextLevel < SceneManager.sceneCountInBuildSettings)
            {
                SceneManager.LoadScene(nextLevel);
            }
            else
            {
                Debug.Log("Du har gennemført alle levels!");
            }
        }
    }
}