using System.Collections;
using UnityEngine;

public class PlayerDeathRespawn : MonoBehaviour
{
    [Header("Death Settings")]
    public string enemyTag = "Enemy";
    public float respawnDelaySeconds = 2f;

    [Header("Respawn")]
    public Transform respawnPoint;

    [Header("Optional Animation / Visual")]
    public Animator animator;
    public string deathTriggerName = "Die";

    [Header("Optional: Disable control while dead")]
    public MonoBehaviour[] scriptsToDisable;

    bool isDead;
    Vector3 fallbackSpawn;

    void Awake()
    {
        fallbackSpawn = transform.position;
        if (animator == null) animator = GetComponentInChildren<Animator>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (isDead) return;
        if (other.CompareTag(enemyTag)) StartCoroutine(DieAndRespawn());
    }

    void OnCollisionEnter(Collision collision)
    {
        if (isDead) return;
        if (collision.collider.CompareTag(enemyTag)) StartCoroutine(DieAndRespawn());
    }

    IEnumerator DieAndRespawn()
    {
        isDead = true;

        // Disable movement/controls
        if (scriptsToDisable != null)
        {
            foreach (var s in scriptsToDisable)
                if (s) s.enabled = false;
        }

        // Trigger animation (optional)
        if (animator && !string.IsNullOrEmpty(deathTriggerName))
            animator.SetTrigger(deathTriggerName);

        // Wait for dead animation time
        yield return new WaitForSeconds(respawnDelaySeconds);

        // Respawn position
        Vector3 spawnPos = respawnPoint ? respawnPoint.position : fallbackSpawn;
        transform.position = spawnPos;

        // Clear velocities if using Rigidbody
        var rb = GetComponent<Rigidbody>();
        if (rb)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        // Re-enable movement/controls
        if (scriptsToDisable != null)
        {
            foreach (var s in scriptsToDisable)
                if (s) s.enabled = true;
        }

        isDead = false;
    }
}