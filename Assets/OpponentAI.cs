using UnityEngine;

public class OpponentAI : MonoBehaviour
{
    [Header("References")]
    public Rigidbody ballRb;
    public Transform ball;
    public Transform hitPoint;
    public Transform playerCourtTarget;   // center / fallback aim point
    public Transform net;
    public Transform playerTransform;     // NEW: used for smart placement
    public Transform[] placementCorners;  // NEW: e.g. back-left, back-right, deep middle, drop near kitchen

    private Rigidbody rb;
    private BallController ballController;

    [Header("Fallback Stats (used when no DifficultyManager is in scene)")]
    public float fallbackMoveSpeed = 6f;
    public float fallbackHitCooldown = 0.5f;
    [Range(0f, 1f)] public float fallbackAccuracy = 0.8f;
    [Range(0f, 1f)] public float fallbackReturnChance = 1f;
    [Range(0f, 1f)] public float fallbackPlacementSkill = 0.1f;
    public float fallbackShotSpeed = 9f;

    [Header("Hitting")]
    public float hitRange = 2f;

    private float lastHitTime;

    // Live stats - re-read each frame so changes take effect instantly
    float MoveSpeed => DifficultyManager.Instance?.CurrentTier != null ? DifficultyManager.Instance.CurrentTier.moveSpeed : fallbackMoveSpeed;
    float HitCooldown => DifficultyManager.Instance?.CurrentTier != null ? DifficultyManager.Instance.CurrentTier.hitCooldown : fallbackHitCooldown;
    float Accuracy => DifficultyManager.Instance?.CurrentTier != null ? DifficultyManager.Instance.CurrentTier.accuracy : fallbackAccuracy;
    float ReturnChance => DifficultyManager.Instance?.CurrentTier != null ? DifficultyManager.Instance.CurrentTier.returnChance : fallbackReturnChance;
    float PlacementSkill => DifficultyManager.Instance?.CurrentTier != null ? DifficultyManager.Instance.CurrentTier.placementSkill : fallbackPlacementSkill;
    float ShotSpeed => DifficultyManager.Instance?.CurrentTier != null ? DifficultyManager.Instance.CurrentTier.shotSpeed : fallbackShotSpeed;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        ballController = ball.GetComponent<BallController>();
    }

    void FixedUpdate()
    {
        if (ball == null) return;

        if (ball.position.x > 0f)
        {
            Vector3 target = new Vector3(ball.position.x, transform.position.y, ball.position.z);
            target.x = Mathf.Clamp(target.x, 1f, 20f);

            Vector3 newPos = Vector3.MoveTowards(transform.position, target, MoveSpeed * Time.fixedDeltaTime);
            rb.MovePosition(newPos);
        }
        else
        {
            Vector3 readyPos = new Vector3(2.87f, transform.position.y, transform.position.z);
            Vector3 newPos = Vector3.MoveTowards(transform.position, readyPos, MoveSpeed * Time.fixedDeltaTime);
            rb.MovePosition(newPos);
        }

        TryHitBall();
    }

    void TryHitBall()
    {
        if (Time.time - lastHitTime < HitCooldown) return;

        float distance = Vector3.Distance(transform.position, ball.position);
        if (distance > hitRange || ball.position.x <= 0f) return;
        if (IsInKitchen()) return;

        // returnChance: chance to actually swing this attempt
        if (Random.value > ReturnChance)
        {
            // "missed" the swing - jitter cooldown so it doesn't keep retrying every frame
            lastHitTime = Time.time - HitCooldown * 0.5f;
            return;
        }

        Vector3 target = PickShotTarget();

        // Accuracy scatter: tighter at higher tiers
        float error = (1f - Accuracy) * 2f;
        target += new Vector3(0, 0, Random.Range(-error, error));

        ballController.HitBall(target, ShotSpeed);
        lastHitTime = Time.time;
    }

    // Lerp between "center target" and "corner farthest from player" based on placementSkill.
    Vector3 PickShotTarget()
    {
        Vector3 centerTarget = playerCourtTarget != null
            ? playerCourtTarget.position
            : new Vector3(-10f, 0.7f, 0f);

        if (PlacementSkill <= 0.01f || placementCorners == null || placementCorners.Length == 0 || playerTransform == null)
            return centerTarget;

        // Find the corner farthest from the player's current position
        Transform farthest = placementCorners[0];
        float farthestDist = -1f;
        for (int i = 0; i < placementCorners.Length; i++)
        {
            if (placementCorners[i] == null) continue;
            float d = Vector3.Distance(placementCorners[i].position, playerTransform.position);
            if (d > farthestDist)
            {
                farthestDist = d;
                farthest = placementCorners[i];
            }
        }

        return Vector3.Lerp(centerTarget, farthest.position, PlacementSkill);
    }

    bool IsInKitchen()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, 0.5f);
        foreach (Collider hit in hits)
            if (hit.CompareTag("Kitchen")) return true;
        return false;
    }
}