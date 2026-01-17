using UnityEngine;

public class ColliderLine : MonoBehaviour
{
    public float targetTime = 10f;
    public Vector3 targetScale = new Vector3(0.3f, 0.3f, 0.3f);
    public bool autoStart = true;

    [SerializeField]
    private float _damagePerSecond = 1f;
    private Vector3 _startScale;
    private float _elapsed;
    private bool _isShrinking;
    private bool _isPlayerInTrigger = false;
    private CircleCollider2D _circleCollider;
    private GameObject _player;
    private PlayerStats _playerStats;
    private PeerManager _peerManager;
    private bool _hasSentCompleteMessage = false;

    private void OnEnable()
    {
        _startScale = transform.localScale;
        _elapsed = 0f;
        _circleCollider = GetComponent<CircleCollider2D>();
        _player = GameObject.FindGameObjectWithTag("Player");
        if (_player != null)
        {
            _playerStats = _player.GetComponent<PlayerStats>();
        }
        _peerManager = FindAnyObjectByType<PeerManager>();
        _hasSentCompleteMessage = false;

        if (autoStart)
        {
            _isShrinking = true;
        }
    }

    public void StartShrink()
    {
        _startScale = transform.localScale;
        _elapsed = 0f;
        _isShrinking = true;
        _hasSentCompleteMessage = false;
    }

    private void Update()
    {
        if (!_isShrinking || targetTime <= 0f)
            return;

        _elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(_elapsed / targetTime);
        transform.localScale = Vector3.Lerp(_startScale, targetScale, t);

        if (Mathf.Approximately(t, 1f))
        {
            _isShrinking = false;
            
            // Send peer message when targetTime ends
            if (!_hasSentCompleteMessage && _peerManager != null)
            {
                PeerMessage message = new PeerMessage
                {
                    type = "game-ended",
                    viewerId = null,
                    x = null,
                    y = null
                };
                string jsonMessage = JsonUtility.ToJson(message);
                _peerManager.SendToPeer(jsonMessage);
                _hasSentCompleteMessage = true;
            }
        }
    }

    private void FixedUpdate()
    {
        // Manually check if player is inside the circle collider (works even when scaling)
        if (_circleCollider != null && _player != null)
        {
            Vector2 circleCenter = (Vector2)transform.position + _circleCollider.offset;
            float circleRadius = _circleCollider.radius * Mathf.Max(transform.localScale.x, transform.localScale.y);
            Vector2 playerPosition = _player.transform.position;
            
            float distanceToPlayer = Vector2.Distance(circleCenter, playerPosition);
            
            if (distanceToPlayer <= circleRadius)
            {
                _isPlayerInTrigger = true;
            }
            else
            {
                _isPlayerInTrigger = false;
            }
        }

        if (!_isPlayerInTrigger && _playerStats != null)
        {
            _playerStats.TakeDamage(_damagePerSecond * Time.fixedDeltaTime);
        }
    }
}