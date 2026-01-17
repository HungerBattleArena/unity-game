
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerStats : MonoBehaviour
{
    public delegate void OnHealthChangedDelegate();
    public OnHealthChangedDelegate onHealthChangedCallback;

    #region Sigleton
    private static PlayerStats instance;

    [System.Obsolete]
    public static PlayerStats Instance
    {
        get
        {
            if (instance == null)
                instance = FindObjectOfType<PlayerStats>();
            return instance;
        }
    }
    #endregion

    [Header("Health Stats")]
    [SerializeField] private float health;
    [SerializeField] private float maxHealth;
    [SerializeField] private float shieldPoints;
    [SerializeField] private float maxTotalHealth;
    [SerializeField] private PlayerHealthBar healthBar;
    [SerializeField] private PlayerShieldBar shieldBar;

    [Header("Combat Stats")]
    [SerializeField] private float fogDuration = 10f;
    [SerializeField] private float speed = 5;
    [SerializeField] private float minSpeed = 5f;
    [SerializeField] private float maxSpeed = 8f;
    [SerializeField] private float damage = 1f;
    [SerializeField] private float minDamage = 1f;
    [SerializeField] private float maxDamage = 10f;

    public float Health { get { return health; } }
    public float MaxHealth { get { return maxHealth; } }
    public float ShieldPoints { get { return shieldPoints; } }
    public float MaxShieldPoints { get { return maxHealth; } }
    public float MaxTotalHealth { get { return maxTotalHealth; } }
    public float Speed { get { return speed; } }
    public float Damage { get { return damage; } }

    void FixedUpdate()
    {
        // Press S key to add shield for testing
        if (Keyboard.current.sKey.isPressed)
        {
            AddShield();
        }

        if (Keyboard.current.lKey.isPressed)
        {
            ActivateFogForDuration();
        }
    }

    public void Heal(float percent)
    {
        float healthAmount = maxHealth * percent;
        this.health += healthAmount;
        ClampHealth();
    }

    public void TakeDamage(float dmg)
    {
        if (shieldPoints > 0)
        {
            if (shieldPoints >= dmg)
            {
                shieldPoints -= dmg;
            }
            else
            {
                float remainingDamage = dmg - shieldPoints;
                shieldPoints = 0;
                health -= remainingDamage;
            }
        }
        else
        {
            health -= dmg;
        }

        healthBar?.UpdatePlayerHealthBar(health, maxHealth);
        shieldBar?.UpdatePlayerShieldBar(shieldPoints, MaxShieldPoints);
        ClampHealth();

        if (health <= 0f)
        {
            Die();
        }
    }



    public void AddHealth()
    {
        if (maxHealth < maxTotalHealth)
        {
            maxHealth += 1;
            health = maxHealth;

            if (onHealthChangedCallback != null)
                onHealthChangedCallback.Invoke();
        }
    }

    public void AddShield()
    {
        shieldPoints += 10;
        shieldBar?.UpdatePlayerShieldBar(shieldPoints, MaxShieldPoints);
    }

    void ClampHealth()
    {
        health = Mathf.Clamp(health, 0, maxHealth);
        
        if (onHealthChangedCallback != null)
            onHealthChangedCallback.Invoke();
    }

    public void BoostSpeed(float percent)
    {
        if (speed < maxSpeed)
        {
            speed += speed * percent < minSpeed ? minSpeed : speed * percent;
        } else {
            speed = maxSpeed;
        }
    }

    public void BoostDamage(float percent)
    {
        if (damage < maxDamage)
        {
            damage += damage * percent < minDamage ? minDamage : damage * percent;
        }
        else
        {
            damage = maxDamage;
        }
    }

    void Die()
    {
        gameObject.SetActive(false);

        // Send peer message about player death
        PeerManager peerManager = FindAnyObjectByType<PeerManager>();
        if (peerManager != null)
        {
            PeerMessage deathMessage = new PeerMessage
            {
                type = "player-died",
                viewerId = null,
                x = null,
                y = null
            };
            string jsonMessage = JsonUtility.ToJson(deathMessage);
            peerManager.SendToPeer(jsonMessage);
        }

        // Pause the game
        Time.timeScale = 0f;
    }

    public void ActivateFogForDuration()
    {
        GameObject fogObject = GameObject.FindGameObjectWithTag("Fog");
        if (fogObject != null)
        {
            SpriteRenderer fogSpriteRenderer = fogObject.GetComponent<SpriteRenderer>();
            if (fogSpriteRenderer != null)
            {
                StartCoroutine(ActivateFogCoroutine(fogSpriteRenderer, fogDuration));
            }
        }
    }

    private IEnumerator ActivateFogCoroutine(SpriteRenderer fogSpriteRenderer, float duration)
    {
        fogSpriteRenderer.enabled = true;
        yield return new WaitForSeconds(duration);
        fogSpriteRenderer.enabled = false;
    }
}
