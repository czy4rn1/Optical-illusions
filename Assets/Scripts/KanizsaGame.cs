using System.Collections;
using UnityEngine;

public class KanizsaGame : MonoBehaviour
{
    public CheckPacLine[] colliders;
    public Drag[] allObjects;
    public Question q;
    public void CheckIfAll()
    {
        foreach(var c in colliders)
        {
            if (!c.correct) return;
        }
        StartCoroutine(FinishWhenReleased());
    }

    IEnumerator FinishWhenReleased()
    {
        foreach (var d in allObjects)
        {
            while (d.dragging) yield return null;
        }
        q.enableAction = false;
        q.def.gameObject.SetActive(true);
        GameState.state.AddPoint(q.type, false);
    }

    void OnEnable()
    {
        q.enableAction = true;
        q.def.gameObject.SetActive(false);
    }
}
