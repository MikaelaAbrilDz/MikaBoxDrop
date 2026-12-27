using UnityEngine.SceneManagement;
using UnityEngine;
using System.Collections;
using TMPro;

public class Killer : MonoBehaviour
{
    [SerializeField] GameObject resetMenu, spawn;
    [SerializeField] AudioSource music;
    [SerializeField] TMP_Text finishText;
    [SerializeField] PlayerController playerController;
    Vector3 camOrigin;

    private void Start()
    {
        camOrigin = Camera.main.transform.position;
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Box"))
        {
            if (playerController.isDead) return;
            playerController.audioManager.playSFX(4, 1);
            music.Pause();
            resetMenu.SetActive(true);
            finishText.text = "You dropped " + playerController.boxes.Count + " boxes and reached " + playerController.reachedHeight.ToString("f2") + " meters!";
            playerController.isDead = true;
            StartCoroutine(MoveCam(camOrigin));
        }

    }
    public void Restart()
    {
        Invoke(nameof(RestartScene), 0.2f);
    }
    private void RestartScene()
    {
        SceneManager.LoadScene(0);
    }

    IEnumerator MoveCam(Vector3 targetPos)
    {
        spawn.transform.SetParent(null, true);
        while ((Camera.main.transform.position - targetPos).magnitude > 0.1f)
        {
            yield return new WaitForSeconds(0.05f);
            Camera.main.transform.position += (targetPos - Camera.main.transform.position).normalized * 0.03f;
        }
    }
}
