using System;
using UnityEngine;

public class Resize : MonoBehaviour
{
    float maxScale;
    public float minScale;
    public Question q;
    void Start()
    {
        maxScale = transform.localScale.x;
    }

    // Update is called once per frame
    void Update()
    {
        if (q.enableAction)
        {
            float scroll = Input.mouseScrollDelta.y;
            if (Mathf.Abs(scroll) < 0.01f) return;
            Rescale(scroll > 0);
        }
    }

    void Rescale(bool x)
    {
        float newScale = x ? Mathf.Clamp(transform.localScale.x + 0.02f, minScale, maxScale) : Mathf.Clamp(transform.localScale.x - 0.02f, minScale, maxScale);
        transform.localScale = new Vector3(newScale, newScale, transform.localScale.z);
    }

    void OnDisable()
    {
        transform.localScale = new Vector3(maxScale, maxScale, transform.localScale.z);
    }
}
