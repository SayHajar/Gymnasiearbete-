using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Hanterar spelarens respawn. Kollision med objekt som har taggen "Danger"
/// skickar tillbaka spelaren till startpositionen (eller en vald respawnPoint).
/// </summary>
public class Playerlife : MonoBehaviour
{
    [Header("Respawn")]
    [Tooltip("Var spelaren ska respawna. Lämnas den tom används platsen spelaren startade på.")]
    public Transform respawnPoint;

    [Tooltip("Hur länge (sekunder) efter en respawn som Danger-objekt ignoreras.")]
    public float invulnerabilityTime = 1f;

    [Tooltip("Paus innan spelaren flyttas tillbaka (0 = direkt).")]
    public float respawnDelay = 0f;

    private Vector3 startPosition;
    private Rigidbody2D rb;
    private CrouchScript crouch;

    private float invulnerableUntil;
    private bool isRespawning;
    public GameObject deathMenu;

    private void Awake()
    {
        Time.timeScale = 1f;
        rb = GetComponent<Rigidbody2D>();
        crouch = GetComponent<CrouchScript>();

        // Kom ihåg var spelaren började i scenen (innan något annat hunnit flytta den)
        startPosition = transform.position;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryRespawn(collision.gameObject);
    }

    // Om spelaren står kvar på ett Danger-objekt när immuniteten tar slut
    private void OnCollisionStay2D(Collision2D collision)
    {
        TryRespawn(collision.gameObject);
    }

    // Om ett Danger-objekt är en trigger istället för en vanlig collider
    private void OnTriggerEnter2D(Collider2D other)
    {
        TryRespawn(other.gameObject);
    }

    private void TryRespawn(GameObject other)
    {
        if (isRespawning) return;
        if (Time.time < invulnerableUntil) return;
        if (other == null || !other.CompareTag("Danger")) return;

        deathMenu.SetActive(true);
        Time.timeScale = 0f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    /// <summary>Flyttar spelaren till respawn-punkten och nollställer rörelsen.</summary>
    public void Respawn()
    {
        if (isRespawning) return;

        if (respawnDelay > 0f)
        {
            StartCoroutine(RespawnRoutine());
            return;
        }

        DoRespawn();
    }

    private IEnumerator RespawnRoutine()
    {
        isRespawning = true;
        yield return new WaitForSeconds(respawnDelay);
        DoRespawn();
        isRespawning = false;
    }

    private void DoRespawn()
    {
        Vector3 target = respawnPoint != null ? respawnPoint.position : startPosition;

        // Om spelaren dog medan den låg ned: ställ upp den så collidern blir rätt.
        if (crouch != null)
            crouch.ForceStandUp();

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.position = target;
            rb.WakeUp();
        }

        transform.position = target;
        Physics2D.SyncTransforms();

        invulnerableUntil = Time.time + Mathf.Max(0f, invulnerabilityTime);
    }
}
