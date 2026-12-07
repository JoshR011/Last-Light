using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[DefaultExecutionOrder(-50)]
public sealed class MovingParkourPlatform : MonoBehaviour
{
    [SerializeField] private Vector3 localTravel = new Vector3(3f, 0f, 0f);
    [SerializeField, Min(0.2f)] private float cycleSeconds = 5f;

    private Rigidbody body;
    private Vector3 origin;
    private Vector3 travel;
    private float elapsed;

    internal Vector3 Velocity { get; private set; }

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.isKinematic = true;
        body.useGravity = false;
        origin = body.position;
        travel = transform.TransformDirection(localTravel);
    }

    private void FixedUpdate()
    {
        float step = Time.fixedDeltaTime;
        float duration = Mathf.Max(0.2f, cycleSeconds);
        elapsed = Mathf.Repeat(elapsed + step, duration);
        float progress = 0.5f - 0.5f * Mathf.Cos(elapsed / duration * 2f * Mathf.PI);
        Vector3 nextPosition = origin + travel * progress;
        Velocity = (nextPosition - body.position) / step;
        body.MovePosition(nextPosition);
    }

    private void OnDisable()
    {
        Velocity = Vector3.zero;
    }
}
