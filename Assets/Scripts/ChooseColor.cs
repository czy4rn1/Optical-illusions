using UnityEngine;

public class ChooseColor : MonoBehaviour
{
    public int nr;
    public Chessboard cs;
    public Color ogColor;
    public Color enterColor;
    public Color pressColor;
    bool mouseOnButton = false;

    void Start()
    {
        ogColor = GetComponent<SpriteRenderer>().color;
        enterColor = new Color(ogColor.r*0.85f, ogColor.g*0.85f, ogColor.b*0.85f);
        pressColor = new Color(ogColor.r*0.65f, ogColor.g*0.65f, ogColor.b*0.65f);
    }

    void OnMouseDown()
    {
        GetComponent<SpriteRenderer>().color = pressColor;
    }

    void OnMouseExit()
    {
        mouseOnButton = false;
        GetComponent<SpriteRenderer>().color = ogColor;
    }

    void OnMouseEnter()
    {
        mouseOnButton = true;
        GetComponent<SpriteRenderer>().color = enterColor;
    }

    void OnMouseUp()
    {       
        GetComponent<SpriteRenderer>().color = ogColor;
        if (!mouseOnButton) return;StartCoroutine(cs.CallMake(nr));
    }

    void OnDisable()
    {
        mouseOnButton = false;
    }

}
