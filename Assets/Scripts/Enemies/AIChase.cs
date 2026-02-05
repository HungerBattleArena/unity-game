using UnityEngine;

public class AIChase : MonoBehaviour
{
    public GameObject player;
    public float speed;
    [Tooltip("Extra speed every 5s (e.g. 0.1 = 10% more per step)")]
    [SerializeField] private float speedScalePer5Seconds = 0.1f;

    private float distance;

    void Start()
    {
        if (player == null)
        {
            player = GameObject.FindWithTag("Player");
            if (player == null)
            {
                Debug.LogWarning("[AIChase] Player not found in scene.");
            }
        }
        int steps = Mathf.FloorToInt(Time.timeSinceLevelLoad / 10f);
        speed *= 1f + speedScalePer5Seconds * steps;
    }

    void Update()
    {
        if (player == null) return;

        distance = Vector2.Distance(transform.position, player.transform.position);
        Vector2 direction = player.transform.position - transform.position;
        transform.position = Vector2.MoveTowards(transform.position, player.transform.position, speed * Time.deltaTime);
        transform.localScale = new Vector3(player.transform.position.x < transform.position.x ? 1 : -1, 1, 1);
    }
}
