using UnityEngine;
using System.Collections;

public class PlayerDeath : MonoBehaviour
{
    private Vector3 spawnPosition;
    private bool isDead = false;

    void Start()
    {
        spawnPosition = transform.position;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy") && !isDead)
        {
            StartCoroutine(Respawn());
        }
    }

    IEnumerator Respawn()
    {
        isDead = true;

        // Stop player movement
        Rigidbody2D rb = GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        // Hide player
        GetComponent<SpriteRenderer>().enabled = false;

        // Wait 1 second
        yield return new WaitForSeconds(1f);

        // Respawn at starting position
        transform.position = spawnPosition;

        // Show player
        GetComponent<SpriteRenderer>().enabled = true;

        isDead = false;
    }
}