using UnityEngine;
using System.Collections;

public class Trampoline : MonoBehaviour
{
    [Header("Bounce Settings")]
    public float bounceForce = 10f;

    [Header("Visual Effect")]
    public float squashAmount = 0.8f;
    public float bounceSpeed = 8f;

    [Header("Particle Effect")]
    public ParticleSystem bounceEffect; // assign in Inspector

    private Vector3 originalScale;
    private bool isBouncing = false;

    void Start()
    {
        originalScale = transform.localScale;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Rigidbody playerRb = collision.gameObject.GetComponent<Rigidbody>();
            if (playerRb != null)
            {
                // Bounce logic
                Vector3 velocity = playerRb.velocity;
                velocity.y = 0;
                playerRb.velocity = velocity;
                playerRb.AddForce(Vector3.up * bounceForce, ForceMode.Impulse);

                // Trigger particle effect (sparkle)
                if (bounceEffect != null)
                {
                    bounceEffect.Stop();   // stop previous
                    bounceEffect.Clear();  // clear particles
                    bounceEffect.Play();   // play once
                }

                // Visual squash effect
                if (!isBouncing)
                    StartCoroutine(SquashEffect());
            }
        }
    }

    IEnumerator SquashEffect()
    {
        isBouncing = true;

        // Squash down
        transform.localScale = new Vector3(originalScale.x, originalScale.y * squashAmount, originalScale.z);

        // Smoothly return to normal size
        float t = 0f;
        while (t < 1f)
        {
            transform.localScale = Vector3.Lerp(transform.localScale, originalScale, t);
            t += Time.deltaTime * bounceSpeed;
            yield return null;
        }

        transform.localScale = originalScale;
        isBouncing = false;
    }
}
