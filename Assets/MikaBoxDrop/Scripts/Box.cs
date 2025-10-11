using Unity.VisualScripting;
using UnityEngine;

public class Box : MonoBehaviour
{
    AudioManager audioManager;
    void Start()
    {
        audioManager = FindAnyObjectByType(typeof(AudioManager)).GetComponent<AudioManager>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Box") || collision.gameObject.CompareTag("Box"))
        {
            audioManager.playSFX(0, Mathf.Min(GetComponent<Rigidbody2D>().linearVelocity.magnitude/5, 1));
        }
        if (collision.gameObject.CompareTag("Metal"))
        {
            audioManager.playSFX(1, Mathf.Min(GetComponent<Rigidbody2D>().linearVelocity.magnitude/5, 1));
        }
    }
}
