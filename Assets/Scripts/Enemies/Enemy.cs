using UnityEngine;
using System.Collections;

public class Enemy : MonoBehaviour
{
    private Rigidbody2D rb;
    [SerializeField] private HealthBar healthBar;
    [SerializeField] private float health;
    [SerializeField] private float maxHealth = 5f;
    [SerializeField] private float damage = 2f;
    [SerializeField] private float exp = 50f;

    private bool isDamagingPlayer = false;
    AudioManager audioManager;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        healthBar = GetComponentInChildren<HealthBar>();
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();

    }

    private void Start()
    {
        health = maxHealth;
        if (healthBar != null)
            healthBar.UpdateHealthBar(health, maxHealth);
    }

    public void TakeDamage(float damageAmount)
    {
        health -= damageAmount;
        audioManager.PlaySFX(audioManager.bulletHit);
        if (healthBar != null)
            healthBar.UpdateHealthBar(health, maxHealth);
        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && !isDamagingPlayer)
        {
            StartCoroutine(DamagePlayerOverTime(collision.gameObject));
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isDamagingPlayer = false;
        }
    }

    private IEnumerator DamagePlayerOverTime(GameObject player)
    {
        isDamagingPlayer = true;
        PlayerStats playerStats = player.GetComponent<PlayerStats>();
        while (isDamagingPlayer && playerStats != null)
        {
            playerStats.TakeDamage(damage);
            yield return new WaitForSeconds(1f);
        }
    }
}