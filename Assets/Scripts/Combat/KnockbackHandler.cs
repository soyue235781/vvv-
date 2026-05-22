using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class KnockbackHandler : MonoBehaviour
{
    [SerializeField] private float defaultDuration = 0.12f;

    private Rigidbody2D body;
    private float knockbackEndTime;

    public bool IsKnockbackActive => Time.time < knockbackEndTime;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    public void ApplyKnockback(Vector2 direction, float force)
    {
        if (force <= 0f || body == null)
        {
            return;
        }

        Vector2 finalDirection = direction.sqrMagnitude > 0.001f ? direction.normalized : Vector2.right;
        body.linearVelocity = finalDirection * force;
        knockbackEndTime = Time.time + defaultDuration;
    }
}
