
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public delegate void OnHealthChangedDelegate();
    public OnHealthChangedDelegate onHealthChangedCallback;

    #region Sigleton
    private static PlayerStats instance;
    [SerializeField] private SpriteRenderer spriteRendererLevelUp;
    [SerializeField] private string levelUpChildName = "LevelUp"; // Name of the child GameObject with the level up sprite
    [SerializeField] private float levelUpDisplayDuration = 0.8f; // How long to show the level up sprite (0 = don't auto-hide)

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
    [SerializeField] private float maxTotalHealth;
    [SerializeField] private PlayerHealthBar healthBar;

    [Header("Combat Stats")]
    [SerializeField] private float speed = 5;


    public float Health { get { return health; } }
    public float MaxHealth { get { return maxHealth; } }
    public float MaxTotalHealth { get { return maxTotalHealth; } }
    public float Speed { get { return speed; } }

    private void Start()
    {
        GetLevelUpSprite();
    }

    private void GetLevelUpSprite()
    {
        if (spriteRendererLevelUp == null)
        {
            Transform levelUpChild = transform.Find(levelUpChildName);
            if (levelUpChild != null)
            {
                spriteRendererLevelUp = levelUpChild.GetComponent<SpriteRenderer>();
            }

            if (spriteRendererLevelUp == null)
            {
                spriteRendererLevelUp = GetComponentInChildren<SpriteRenderer>();
            }
        }

        if (spriteRendererLevelUp != null)
        {
            spriteRendererLevelUp.gameObject.SetActive(false);
        }
        else
        {
            Debug.LogWarning("PlayerStats: Level Up SpriteRenderer not found! Make sure to assign it in the inspector or name the child GameObject '" + levelUpChildName + "'");
        }
    }


    public void Heal(float health)
    {
        this.health += health;
        ClampHealth();
    }

    public void TakeDamage(float dmg)
    {
        health -= dmg;
        UnityEngine.Debug.Log("Player took " + dmg + " damage. Current health: " + health);
        healthBar?.UpdatePlayerHealthBar(health, maxHealth);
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

    void ClampHealth()
    {
        health = Mathf.Clamp(health, 0, maxHealth);
        
        if (onHealthChangedCallback != null)
            onHealthChangedCallback.Invoke();
    }

    void BoostSpeed(float percent)
    {
        speed += 0.1f;
    }

    public void LevelUp()
    {
        if (spriteRendererLevelUp != null)
        {
            spriteRendererLevelUp.gameObject.SetActive(true);

            // Auto-deactivate after duration if specified
            if (levelUpDisplayDuration > 0f)
            {
                StartCoroutine(HideLevelUpSpriteAfterDelay(levelUpDisplayDuration));
            }
        }
        else
        {
            Debug.LogWarning("PlayerStats: Cannot activate level up sprite - SpriteRenderer is null!");
        }
    }

    private IEnumerator HideLevelUpSpriteAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (spriteRendererLevelUp != null)
        {
            spriteRendererLevelUp.gameObject.SetActive(false);
        }
    }

    void Die()
    {
        gameObject.SetActive(false);
    }
}
