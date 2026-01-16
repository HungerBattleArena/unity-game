using UnityEngine;

public class Trap : MonoBehaviour
{
   [SerializeField] private float damage = 10f;

   private void OnTriggerEnter2D(Collider2D other)
   {
    if (other.gameObject.CompareTag("Player"))
    {
        other.gameObject.GetComponent<PlayerStats>().TakeDamage(damage);
        Destroy(gameObject);
    }
   }
}
