using Unity.VisualScripting;
using UnityEngine;

public class Box : MonoBehaviour
{
    AudioManager audioManager;
    [SerializeField] GameObject selectedVisual;
    bool hasBecomeOld = false;
    enum BoxType
    {
        wood,
        metal
    }
    [SerializeField] BoxType boxType;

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
        if (collision.gameObject.CompareTag("Box"))
        {
            Box box = collision.gameObject.GetComponent<Box>();
            float impactSpeed = Mathf.Max(GetComponent<Rigidbody2D>().linearVelocity.magnitude, box.GetComponent<Rigidbody2D>().linearVelocity.magnitude);

            if (box.boxType == Box.BoxType.wood)
            {
                audioManager.playSFX(0, Mathf.Min(impactSpeed / 2, 1));
            }
            else if (box.boxType == Box.BoxType.metal)
            {
                audioManager.playSFX(1, Mathf.Min(impactSpeed / 2, 1));
            }
        }
        if (collision.gameObject.CompareTag("Metal"))
        {
            audioManager.playSFX(1, Mathf.Min(GetComponent<Rigidbody2D>().linearVelocity.magnitude, 1));
        }
    }
}
