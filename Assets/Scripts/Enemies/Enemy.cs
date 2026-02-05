using UnityEngine;
using System.Collections;

public class Enemy : MonoBehaviour
{
    private Rigidbody2D rb;
    [SerializeField] private HealthBar healthBar;
    [SerializeField] private float health;
    [SerializeField] private float maxHealth = 5f;
    [SerializeField] private float intiDamage = 2f;
    [Tooltip("Extra max health every 5s (e.g. 0.3 = 30% more per step)")]
    [SerializeField] private float healthScalePer5Seconds = 0.3f;
    [Tooltip("Extra damage every 5s (e.g. 0.3 = 30% more per step)")]
    [SerializeField] private float damageScalePer5Seconds = 0.3f;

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
        int steps = Mathf.FloorToInt(Time.timeSinceLevelLoad / 5f);
        float healthMult = 1f + healthScalePer5Seconds * steps;
        float damageMult = 1f + damageScalePer5Seconds * steps;

        maxHealth *= healthMult;
        intiDamage *= damageMult;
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
            playerStats.TakeDamage(intiDamage);
            yield return new WaitForSeconds(1f);
        }
    }
}