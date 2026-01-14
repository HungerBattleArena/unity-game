using UnityEngine;

/// <summary>
/// Scales this GameObject (and its collider) down over a given duration.
/// Attach this to an object with a Collider/Collider2D and set the target time in seconds.
/// </summary>
public class ColliderLine : MonoBehaviour
{
    public float targetTime = 10f;
    public Vector3 targetScale = new Vector3(0.3f, 0.3f, 0.3f);
    public bool autoStart = true;

    private Vector3 _startScale;
    private float _elapsed;
    private bool _isShrinking;

    private void OnEnable()
    {
        _startScale = transform.localScale;
        _elapsed = 0f;

        if (autoStart)
        {
            _isShrinking = true;
        }
    }

    /// <summary>
    /// Call this from other scripts to start the shrinking.
    /// </summary>
    public void StartShrink()
    {
        _startScale = transform.localScale;
        _elapsed = 0f;
        _isShrinking = true;
    }

    private void Update()
    {
        if (!_isShrinking || targetTime <= 0f)
            return;

        _elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(_elapsed / targetTime);

        // Lerp from start scale to target scale over time
        transform.localScale = Vector3.Lerp(_startScale, targetScale, t);

        // When finished, stop updating
        if (Mathf.Approximately(t, 1f))
        {
            _isShrinking = false;
        }
    }
}