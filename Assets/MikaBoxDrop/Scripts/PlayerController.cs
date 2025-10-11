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
    void Start()
    {
        tallestBox = boxes.Last().transform;
    }

    // Update is called once per frame
    void Update()
    {
    }
    private void CheckCam()
    {
        if(Camera.main.transform.position.y -2 < tallestBox.position.y)
        {
            Vector3 newCamPos = new Vector3(Camera.main.transform.position.x, tallestBox.position.y + 2, -10);
            StartCoroutine(MoveCam(newCamPos));
        }
    }
    public void Drop()
    {
        if (boxes.Last().GetComponent<Rigidbody2D>().linearVelocity.magnitude > 0.01f) return;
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
        yield return new WaitForSeconds(1f);
        while (box.GetComponent<Rigidbody2D>().linearVelocity.magnitude > 0.01f)
        {
            yield return new WaitForEndOfFrame();
        }
        if(boxes.Last().transform.position.y > tallestBox.position.y) tallestBox = boxes.Last().transform;
        reachedHeight = tallestBox.position.y;
        CheckCam();
        audioManager.playSFX(3, 1);
        GameObject newBox = Instantiate(boxPrefabs[Random.Range(0, boxPrefabs.Length)], spawn);
        pinzaAnim.SetInteger("Size", (int)newBox.GetComponent<BoxCollider2D>().size.x);
        newBox.tag = "Box";
        boxes.Last().tag = "OldBox";
        boxes.Add(newBox);
    }
    IEnumerator MoveCam(Vector3 targetPos)
    {
        while ((Camera.main.transform.position - targetPos).magnitude > 0.1f)
        {
            yield return new WaitForSeconds(0.05f);
            Camera.main.transform.position += (targetPos - Camera.main.transform.position).normalized * 0.05f;
        }
    }
}
