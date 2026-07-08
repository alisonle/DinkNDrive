using UnityEngine;

public class FloatingTitle : MonoBehaviour
{
    [Header("Float Settings")]
    public float floatHeight = 10f;    // how far up and down it moves
    public float floatSpeed = 1.5f;    // how fast it bobs

    [Header("Rotation Settings")]
    public float tiltAmount = 3f;      // how much it tilts side to side
    public float tiltSpeed = 1f;     // how fast it tilts

    [Header("Scale Settings")]
    public bool doPulse = true;
    public float pulseAmount = 0.05f;  // how much it grows/shrinks
    public float pulseSpeed = 1f;      // how fast it pulses

    private Vector3 startPos;
    private Vector3 startScale;

    void Start()
    {
        startPos = transform.localPosition;
        startScale = transform.localScale;
    }

    void Update()
    {
        // Float up and down
        float newY = startPos.y + Mathf.Sin(Time.time * floatSpeed) * floatHeight;
        transform.localPosition = new Vector3(startPos.x, newY, startPos.z);

        // Gentle tilt
        float tilt = Mathf.Sin(Time.time * tiltSpeed) * tiltAmount;
        transform.localRotation = Quaternion.Euler(0f, 0f, tilt);

        // Subtle pulse
        if (doPulse)
        {
            float pulse = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;
            transform.localScale = startScale * pulse;
        }
    }
}