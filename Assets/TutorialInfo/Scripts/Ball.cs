using UnityEngine;

public class Ball : MonoBehaviour
{
    private Vector3 initialPosition;
    private Rigidbody rb;

    void Start()
    {
        initialPosition = transform.position;
        rb = GetComponent<Rigidbody>();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.CompareTag("Paddle")) // for when we implement different paddles
        { // right now, the giant rectangle box collider on the player is preventing angle physics on the ball
            // ContactPoint contact = collision.contacts[0];

            // Vector3 hitDirection = (transform.position - contact.point).normalized;

            // float hitStrength = 10f;

            // rb.linearVelocity = hitDirection * hitStrength;
        }

        if (collision.transform.CompareTag("Wall")) // BallBounce has been added to walls instead
        {
            // rb.linearVelocity = Vector3.zero;
            // transform.position = initialPosition;
        }
    }
}