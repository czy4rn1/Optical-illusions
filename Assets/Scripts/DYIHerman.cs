using System.Collections;
using UnityEngine;

public class DYIHerman : MonoBehaviour
{
    public Question q;
    public SpriteRenderer background, grid;
    public GameObject ogGrid;
    bool black = true;
    Color ogColor = new Color(0, 0, 0);
    bool mouseOnGrid = false;
    Coroutine coroutine;
    bool gridActive = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F) && q.enableAction)
        {
            ogGrid.SetActive(gridActive);
            if (gridActive)
            {
                if (coroutine != null) StopCoroutine(coroutine);
                background.color = grid.color = ogColor;
                mouseOnGrid = false;
                black = true;
            }
            background.gameObject.SetActive(!gridActive);
            grid.gameObject.SetActive(!gridActive);
            gridActive = !gridActive;
        }
    }

    void OnEnable()
    {
        background.gameObject.SetActive(false);
        grid.gameObject.SetActive(false);
    }

    void OnMouseOver()
    {
        if (gridActive) mouseOnGrid = true;
    }

    void OnMouseUp()
    {
        if (mouseOnGrid)  {
            if (coroutine != null) StopCoroutine(coroutine);
            coroutine = StartCoroutine(ChangeColor());
        }
    }

    void OnMouseExit()
    {
        mouseOnGrid = false;
    }

    void OnDisable()
    {
        mouseOnGrid = false;
        background.color = grid.color = ogColor;
        gridActive = false;
        ogGrid.SetActive(true);
    }

    IEnumerator ChangeColor()
    {
        Color curColor = grid.color;
        Color realTarget = black ? new Color(1, 1, 1) : ogColor;
        black = !black;
        for (float time = 0f; time < 1f; time+=Time.deltaTime)
        {
            grid.color = Color.Lerp(curColor, realTarget, time / 1f);
            yield return null;
        }
        coroutine = null;
    }
}
