// BallCurve.cs
using UnityEngine;

public class BallCurve : MonoBehaviour
{
    float lateralForce = 0f;
    float duration = 0f;
    float elapsed = 0f;
    bool active = false;
    Rigidbody rb;
    Vector3 lateralDir;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Takes the launch direction directly
    public void ApplyCurve(float force, Vector3 launchDir, float curveDuration = 0.8f)
    {
        if (Mathf.Approximately(force, 0f)) return;

        // Perpendicular to travel direction in the horizontal plane
        Vector3 flatDir = new Vector3(launchDir.x, 0, launchDir.z).normalized;
        lateralDir = Vector3.Cross(flatDir, Vector3.up).normalized;

        lateralForce = force;
        duration = curveDuration;
        elapsed = 0f;
        active = true;

        Debug.Log($"[BallCurve] Started | force: {force:F2} | lateralDir: {lateralDir}");
    }

    void FixedUpdate()
    {
        if (!active) return;

        elapsed += Time.fixedDeltaTime;
        if (elapsed >= duration)
        {
            active = false;
            Debug.Log("[BallCurve] Finished");
            return;
        }

        float t = 1f - (elapsed / duration);
        rb.AddForce(lateralDir * lateralForce * t, ForceMode.Acceleration);
    }

    public void Reset()
    {
        active = false;
        lateralForce = 0f;
        elapsed = 0f;
    }
}