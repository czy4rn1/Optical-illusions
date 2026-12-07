using System;
using UnityEngine;

public class Drag : MonoBehaviour
{
    Camera cam;
    public bool dragging;
    public Vector3 ogPos;
    Vector3 localOgPos;
    Vector3 offsetWorld;
    public GameObject def;
    public float minX, maxX, minY, maxY;
    public Question question;
    public Drag[] allObjects;
    public bool dragY = false;
    bool initialized = false;
    void Start()
    {
        cam = Camera.main;
        ogPos = transform.position;
        localOgPos = transform.localPosition;
        initialized = true;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R) && !dragging && question.enableAction) {
            transform.position = ogPos;
            def.SetActive(true);
        }
    }

    void OnMouseDown()
    {
        if (question.enableAction) {
            offsetWorld = transform.position - MouseWorld();
            def.SetActive(false);
            dragging = true;
        }
    }

    void OnMouseDrag()
    {
        if (dragging && question.enableAction) {
            Vector3 targetWorld = MouseWorld() + offsetWorld;
            Vector3 local = transform.parent.InverseTransformPoint(targetWorld);
            local.x = Math.Clamp(local.x, minX, maxX);
            if (!dragY) local.y = localOgPos.y;
            else local.y = Math.Clamp(local.y, minY, maxY);
            local.z = localOgPos.z;
            transform.localPosition = local;
        }
    }

    void OnMouseUp()
    {
        if (question.enableAction) {
            dragging = false;
            foreach (var d in allObjects) if (d.transform.position.x != d.ogPos.x) return;
            def.SetActive(true);
        }
    }

    void OnDisable()
    {
        if (initialized) transform.position = ogPos;
        dragging = false;
    }

    Vector3 MouseWorld()
    {
        Vector3 m = Input.mousePosition;
        m.z = Mathf.Abs(transform.position.z - cam.transform.position.z);
        Vector3 p = cam.ScreenToWorldPoint(m);
        p.z = transform.position.z;
        return p;
    }
}
