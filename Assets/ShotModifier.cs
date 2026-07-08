// ShotModifier.cs
using UnityEngine;

public class ShotModifier : MonoBehaviour
{
    // rawDirection is already the correct ballistic direction * speed
    // We only scale the magnitude, never change the direction
    public Vector3 ApplyPaddleEffects(Vector3 rawVelocity, PaddleData paddle)
    {
        if (paddle == null) return rawVelocity;

        Vector3 velocity = rawVelocity;
        velocity = ApplyDoubler(velocity, paddle);
        velocity = ApplySpin(velocity, paddle);
        return velocity;
    }

    // Doubler scales the whole velocity uniformly so the arc is preserved
    Vector3 ApplyDoubler(Vector3 velocity, PaddleData paddle)
    {
        float chance = paddle.doubler / 10f;
        if (Random.value < chance)
        {
            Debug.Log("[Paddle] Doubler triggered!");
            return velocity * 2f;
        }
        return velocity;
    }

    // Spin adds a small Y bias but scaled relative to current speed
    // so it never overwhelms the ballistic arc
    Vector3 ApplySpin(Vector3 velocity, PaddleData paddle)
    {
        float chance = paddle.spin / 10f;
        if (Random.value < chance)
        {
            bool topspin = Random.value > 0.5f;
            // Scale spin relative to velocity magnitude so it stays proportional
            float spinStrength = velocity.magnitude * (paddle.spin / 10f) * 0.15f;
            float yAdjust = topspin ? -spinStrength : spinStrength;
            velocity += new Vector3(0, yAdjust, 0);
            Debug.Log($"[Paddle] {(topspin ? "Topspin" : "Backspin")} applied: {yAdjust:F1}");
        }
        return velocity;
    }

    public float GetCurveForce(PaddleData paddle)
    {
        if (paddle == null) return 0f;
        float chance = paddle.curve / 10f;
        float roll = Random.value;
        Debug.Log($"[Curve] Roll: {roll:F2} | Needed: < {chance:F2} | Curve stat: {paddle.curve}");
        if (roll < chance)
        {
            float maxForce = 8f;
            float direction = Random.value > 0.5f ? 1f : -1f;
            float force = direction * (paddle.curve / 10f) * maxForce;
            Debug.Log($"[Curve] Triggered! Force: {force:F2}");
            return force;
        }
        return 0f;
    }

    // Accuracy is now handled directly in Player.cs
    public Vector3 ApplyAccuracy(Vector3 intendedTarget, PaddleData paddle,
                                  Vector3 backLeft, Vector3 backRight)
    {
        float chance = paddle.accuracy / 10f;
        if (Random.value < chance)
        {
            bool useRight = Vector3.Distance(intendedTarget, backRight)
                          < Vector3.Distance(intendedTarget, backLeft);
            Vector3 corner = useRight ? backRight : backLeft;
            float lerpStrength = paddle.accuracy / 10f;
            Vector3 snapped = Vector3.Lerp(intendedTarget, corner, lerpStrength * 0.7f);
            Debug.Log($"[Paddle] Accuracy snap to {(useRight ? "back-right" : "back-left")}");
            return snapped;
        }
        return intendedTarget;
    }
}