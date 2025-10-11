using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] AudioClip[] sfx;
    AudioSource audioSource;
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void playSFX(int sound, float volume)
    {
        audioSource.PlayOneShot(sfx[sound], volume);
    }
}
