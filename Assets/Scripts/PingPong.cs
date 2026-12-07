using UnityEngine;

public class PingPong : MonoBehaviour
{
    Vector3 ogPos;
    bool goRight;
    public float minX, maxX;
    public float speed;
    public bool up;
    public Question q;
    void Start()
    {
        ogPos = new Vector3(minX, up ? 0.692f : 0.202f, 0f);
        transform.localPosition = ogPos;
    }

    void Update()
    {   if (!q.gameObject.activeInHierarchy) return;
        if (goRight)
        {
            if (transform.localPosition.x < maxX) transform.localPosition = new Vector3(transform.localPosition.x + speed*Time.deltaTime, transform.localPosition.y, transform.localPosition.z);
            else goRight = false;
        }
        else
        {
            if (transform.localPosition.x > minX) transform.localPosition = new Vector3(transform.localPosition.x - speed*Time.deltaTime, transform.localPosition.y, transform.localPosition.z);
            else goRight = true;
        }
    }

    void OnDisable()
    {
        transform.localPosition = ogPos;
    }

    void OnEnable()
    {
        transform.localPosition = ogPos;
    }
}
