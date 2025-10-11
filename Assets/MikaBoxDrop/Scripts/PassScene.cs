using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class PassScene : MonoBehaviour
{
    VideoPlayer videoPlayer;
    AudioSource audioPlayer;
    private void Start()
    {
        videoPlayer = GetComponent<VideoPlayer>();
        audioPlayer = GetComponent<AudioSource>();

        audioPlayer.Play();
        videoPlayer.Play();
    }
    private void Update()
    {
        if (videoPlayer.time > 3.5f)
        {
            SceneManager.LoadScene(1);
        }
    }
}
