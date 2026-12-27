using UnityEngine;

public class Pinza : MonoBehaviour
{
    [SerializeField] AudioManager audioManager;
    public void Open()
    {
        audioManager.playSFX(2, .25f);
    }
}
