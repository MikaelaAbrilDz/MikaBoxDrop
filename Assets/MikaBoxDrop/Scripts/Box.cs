using Unity.VisualScripting;
using UnityEngine;

public class Box : MonoBehaviour
{
    AudioManager audioManager;
    [SerializeField] GameObject selectedVisual;
    bool hasBecomeOld = false;
    void Start()
    {
        audioManager = FindAnyObjectByType(typeof(AudioManager)).GetComponent<AudioManager>();
        LeanTween.scale(selectedVisual, Vector3.one * 0.34f, 1f).setEase(LeanTweenType.easeInOutExpo);
    }
    private void Update()
    {
        if (gameObject.CompareTag("OldBox") && !hasBecomeOld)
        {
            hasBecomeOld = true;
            LeanTween.scale(selectedVisual, Vector3.one * 0, 1f).setEase(LeanTweenType.easeInOutExpo);
        }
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
