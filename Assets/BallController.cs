using UnityEngine;

public class BallController : MonoBehaviour
{
    public int bounceCount = 0;
    public string lastSide = "";    // last court the ball bounced on
    public string lastHitter = "";  // last player/AI that struck the ball

    [Header("Out of Bounds Detection")]
    [Tooltip("If the ball's Y drops to/below this AND it hasn't bounced on a court, it's out.")]
    public float groundY = 0.1f;

    [Tooltip("Max time the ball can stay 'live' after being hit before the rally is auto-resolved.")]
    public float maxAirTime = 6f;

    [Tooltip("Min interval between two bounce-trigger registrations (avoids double-counting overlapping triggers).")]
    public float bounceCooldown = 0.05f;

    private PickleballRules rules;
    private Rigidbody rb;
    private Vector3 initialPosition;

    private bool inFlight = false;
    private float flightStartTime;
    private bool bouncedOnCourtSinceHit = false;
    private float lastBounceRegisterTime = -1f;

    void Start()
    {
        rules = FindFirstObjectByType<PickleballRules>();
        rb = GetComponent<Rigidbody>();
        initialPosition = transform.position;
        rb.angularDamping = 5f;
        rb.maxAngularVelocity = 0;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
    }

    void Update()
    {
        if (!inFlight) return;

        // Watchdog 1 - ball reached the floor area
        if (transform.position.y <= groundY)
        {
            if (!bouncedOnCourtSinceHit)
            {
                CallOutOfBounds("Missed Court", awardAgainst: lastHitter);
                return;
            }
            // else: bounced legally and is now resting; air-time watchdog handles "no return"
        }

        // Watchdog 2 - rally hasn't resolved in time
        if (Time.time - flightStartTime > maxAirTime)
        {
            if (bouncedOnCourtSinceHit)
                CallOutOfBounds("Not Returned", awardAgainst: lastSide);
            else
                CallOutOfBounds("Air time exceeded", awardAgainst: lastHitter);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log($"[BallController] Hit: {other.name} | tag: {other.tag} | velocity: {rb.linearVelocity.magnitude:F1}");

        if (Time.time - lastBounceRegisterTime < bounceCooldown) return;

        if (other.CompareTag("PlayerCourt"))
        {
            lastBounceRegisterTime = Time.time;
            bouncedOnCourtSinceHit = true;
            HandleBounce("Player");
        }
        else if (other.CompareTag("OpponentCourt"))
        {
            lastBounceRegisterTime = Time.time;
            bouncedOnCourtSinceHit = true;
            HandleBounce("Opponent");
        }
        else if (other.CompareTag("Out"))
        {
            // Optional - still works if you have an Out volume
            CallOutOfBounds("Out trigger", awardAgainst: lastHitter);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.CompareTag("Net"))
        {
            Debug.Log("Net hit!");
            string blame = !string.IsNullOrEmpty(lastHitter) ? lastHitter : lastSide;
            if (rules != null) rules.OnNetHit(blame);
            inFlight = false;
            return;
        }

        if (collision.transform.CompareTag("Wall"))
        {
            // If a legal court bounce already happened, the receiver is at fault for not returning.
            // Otherwise, the hitter sent it straight into the wall - they're at fault.
            string blame = bouncedOnCourtSinceHit ? lastSide : lastHitter;
            CallOutOfBounds("Hit Wall", awardAgainst: blame);
            return;
        }
    }

    public void HitBall(Vector3 target) => HitBall(target, 9f);

    public void HitBall(Vector3 target, float speed)
    {
        float arcHeight = 7f;
        Vector3 direction = target - transform.position;
        direction.y = 0f;
        direction = direction.normalized;
        Vector3 velocity = direction * speed;
        velocity.y = arcHeight;
        rb.linearVelocity = velocity;

        MarkHit("Opponent");
    }

    /// Call this from any hitter (Player, OpponentAI) right after applying force to the ball.
    public void MarkHit(string hitter)
    {
        lastHitter = hitter;
        bounceCount = 0;
        bouncedOnCourtSinceHit = false;
        inFlight = true;
        flightStartTime = Time.time;
    }

    void HandleBounce(string side)
    {
        if (side == lastSide) bounceCount++;
        else { bounceCount = 1; lastSide = side; }

        Debug.Log("Bounce on " + side + " | Count: " + bounceCount);
        if (rules != null) rules.OnBounce(side, bounceCount);
    }

    void CallOutOfBounds(string reason, string awardAgainst)
    {
        if (!inFlight) return;
        inFlight = false;

        string blame = !string.IsNullOrEmpty(awardAgainst) ? awardAgainst : lastSide;
        Debug.Log($"[OOB] {reason} | awardAgainst: {blame}");
        if (rules != null) rules.OnOutOfBounds(blame);
    }

    public void ResetBall()
    {
        bounceCount = 0;
        lastSide = "";
        lastHitter = "";
        inFlight = false;
        bouncedOnCourtSinceHit = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.position = initialPosition;
    }
}