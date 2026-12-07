using System.Collections;
using UnityEngine;

public class Chessboard : MonoBehaviour
{
    public SpriteRenderer[] Layers = new SpriteRenderer[3];
    public Color ogColor;
    Coroutine coroutine;
    public Color[] possibleColors = new Color[4];
    public int chosenColor;


    public IEnumerator CallMake(int nr)
    {
        if (coroutine != null) StopCoroutine(coroutine);
        chosenColor = nr;
        yield return coroutine = StartCoroutine(MakeChess());
    }

    IEnumerator MakeChess()
    {
        foreach(var l in Layers) l.color = ogColor;
        for (int i=0; i<Layers.Length; i++) yield return ChangeColor(i);
    }

    void OnDisable()
    {
        foreach(var l in Layers) l.color = ogColor;
    }

    IEnumerator ChangeColor(int i)
    {
        Color curColor = Layers[i].color;
        Color realTarget = new Color(possibleColors[chosenColor].r*(1-i*0.3f), possibleColors[chosenColor].g*(1-i*0.3f), possibleColors[chosenColor].b*(1-i*0.3f));
        for (float time = 0f; time < 2f; time+=Time.deltaTime)
        {
            Layers[i].color = Color.Lerp(curColor, realTarget, time / 2f);
            yield return null;
        }
    }
}
