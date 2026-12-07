using UnityEngine;

public class MyButton : MonoBehaviour
{
    Color ogColor;
    public Color overColor;
    public Color pressColor;
    SpriteRenderer sr;
    bool mouseOnButton = false;
    bool pressed = false;
    
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        ogColor = sr.color;
    }   

    void OnEnable()
    {
        mouseOnButton = false;
        pressed = false;
        if (sr != null) sr.color = ogColor;
    }

    void OnDisable()
    {
        mouseOnButton = false;
        pressed = false;
    }

    public void OnMouseOver()
    {
        if (pressed) return;
        mouseOnButton = true;
        sr.color = overColor;
    }

    public void OnMouseExit()
    {
        mouseOnButton = false;
        sr.color = ogColor;
    }

    public void OnMouseDown()
    {
        pressed = true;
        sr.color = pressColor;
    }

    public void OnMouseUp()
    {
        pressed = false;
        sr.color = mouseOnButton ? overColor : ogColor;
        if (mouseOnButton) ButtonFunction();
    }

    public virtual void ButtonFunction()
    {
        
    }

}
