using System;
using UnityEngine;

public class PingPong : MonoBehaviour
{
    Vector3 ogPos;
    bool goRight;
    public float minX, maxX;
    public float speed;
    public bool up;
    public Question q;
    Vector3 ogScale = new Vector3(0.25f, 0.08f, 1f);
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
        if (q.enableAction)
        {
            if (Input.GetKeyDown(KeyCode.UpArrow)) speed = Mathf.Clamp(speed+0.1f, 0.05f, 0.95f);
            else if (Input.GetKeyDown(KeyCode.DownArrow)) speed = Mathf.Clamp(speed-0.1f, 0.05f, 0.95f);
            else if (Input.GetKeyDown(KeyCode.RightArrow)) transform.localScale = new Vector3(Mathf.Clamp(transform.localScale.x+0.03f, 0.16f, 0.34f), transform.localScale.y, transform.localScale.z);
            else if (Input.GetKeyDown(KeyCode.LeftArrow)) transform.localScale = new Vector3(Mathf.Clamp(transform.localScale.x-0.03f, 0.16f, 0.34f), transform.localScale.y, transform.localScale.z);
            else if (Input.GetKeyDown(KeyCode.R)) Reset();
        }
    }

    void Reset()
    {
        transform.localScale = ogScale;
        speed = 0.15f;
    }

    void OnDisable()
    {
        transform.localPosition = ogPos;
        Reset();

    }

    void OnEnable()
    {
        transform.localPosition = ogPos;
        Reset();
    }
}
