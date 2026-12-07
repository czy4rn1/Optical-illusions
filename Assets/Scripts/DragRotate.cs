using System.Collections;
using UnityEngine;

public class Rotate : MonoBehaviour
{
    public Question q;
    public Drag drag;
    Coroutine coroutine;
    public float curAngle = 0f;
    public bool isLine = false;
    int lineStage = 0;
    int pacmanStage = 0;
    public float[] rotationAngles = {0f, 118.8f, -118.8f};
    public float[] pacmanRotation = {0f, -62f, -119.5f, -180f, -241.8f, -299f};
    
    void Start()
    {
        drag = GetComponent<Drag>();
    }

    void Update()
    {
        if (q.enableAction && Input.GetKeyDown(KeyCode.RightArrow) && drag.dragging)
        {
            if (coroutine == null) coroutine = StartCoroutine(RotateObject(true));
        }
        else if (q.enableAction && Input.GetKeyDown(KeyCode.LeftArrow) && drag.dragging)
        {
            if (coroutine == null) coroutine = StartCoroutine(RotateObject(false));
        }
    }

    void OnDisable()
    {
        transform.rotation = Quaternion.identity;
        curAngle = 0f;
    }

    IEnumerator RotateObject(bool right)
    {
        curAngle = 0;
        if (isLine)
        {
            lineStage = !right ? lineStage+1 : lineStage-1;
            if (lineStage == -1) lineStage = 2;
            if (lineStage == 3) lineStage = 0;
            curAngle = rotationAngles[lineStage];
        }
        else
        {
            pacmanStage = !right ? pacmanStage+1 : pacmanStage-1;
            if (pacmanStage == -1) pacmanStage = 5;
            if (pacmanStage == 6) pacmanStage = 0;
            curAngle = pacmanRotation[pacmanStage];
        }
        Quaternion target = Quaternion.Euler(0f, 0f, curAngle);
        Quaternion start = transform.rotation;
        for (float time = 0f; time < 0.5f; time += Time.deltaTime / 0.5f)
        {
            float k = Mathf.SmoothStep(0f, 1f, time);
            transform.rotation = Quaternion.Slerp(start, target, k);
            yield return null;
        }
        transform.rotation = target;
        coroutine = null;
    }



}
