using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{
    public List<GameObject> boxes = new List<GameObject>();
    [SerializeField] Animator pinzaAnim;
    [SerializeField] GameObject[] boxPrefabs;
    [SerializeField] Transform spawn;
    public AudioManager audioManager;
    private Transform tallestBox;
    public float reachedHeight;
    public bool isDead = false, isDropping = false;
    void Start()
    {
        tallestBox = boxes.Last().transform;
    }

    // Update is called once per frame
    void Update()
    {
    }
    IEnumerator CheckCam(GameObject box)
    {
        yield return new WaitForSeconds(0.8f);
        if (box.transform.position.y > tallestBox.position.y) tallestBox = box.transform;
        reachedHeight = tallestBox.position.y;
        if (Camera.main.transform.position.y -3 < tallestBox.position.y)
        {
            Vector3 newCamPos = new Vector3(Camera.main.transform.position.x, tallestBox.position.y + 2, -16);
            StartCoroutine(MoveCam(newCamPos));
        }
    }
    public void Drop()
    {
        if (isDead || isDropping) return;
        pinzaAnim.SetInteger("Size", 0);
        Invoke(nameof(RealDrop), 0.1f);
    }
    private void RealDrop()
    {
        boxes.Last().gameObject.transform.SetParent(null);
        boxes.Last().GetComponent<Rigidbody2D>().simulated = true;
        StartCoroutine(NextBox(boxes.Last()));
    }
    IEnumerator NextBox(GameObject box)
    {
        isDropping = true;
        yield return new WaitForSeconds(1f);
        isDropping = false;
        StartCoroutine (CheckCam(boxes.Last()));
        audioManager.playSFX(3, .25f);
        GameObject newBox = Instantiate(boxPrefabs[Random.Range(0, boxPrefabs.Length)], spawn);
        pinzaAnim.SetInteger("Size", (int)newBox.GetComponent<BoxCollider2D>().size.x);
        newBox.tag = "Box";
        boxes.Add(newBox);
    }
    IEnumerator MoveCam(Vector3 targetPos)
    {
        while ((Camera.main.transform.position - targetPos).magnitude > 0.1f)
        {
            yield return new WaitForSeconds(0.05f);
            if (isDead) yield break;
            Camera.main.transform.position += (targetPos - Camera.main.transform.position).normalized * 0.05f;
        }
    }
}
