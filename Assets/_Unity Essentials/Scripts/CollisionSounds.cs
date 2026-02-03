using UnityEngine;

public class CollisionSounds : MonoBehaviour
{
    public AudioClip collisionSound;
    private AudioSource audioSource;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Get or add AudioSource component
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        // Assign the sound clip if not assigned in Inspector
        if (collisionSound != null && audioSource.clip == null)
        {
            audioSource.clip = collisionSound;
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnCollisionEnter(Collision collision)
    {
        bool isBall = gameObject.CompareTag("Ball");
        bool shouldPlay = isBall || !collision.gameObject.CompareTag("Block");

        if (shouldPlay && collision.relativeVelocity.magnitude > 0.5f)
        {
            audioSource.PlayOneShot(collisionSound);
        }
    }
}
