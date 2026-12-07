using UnityEngine;

public class CheckPacLine : MonoBehaviour
{
    public bool correct;
    public int correctLine;
    public int correctPac;
    public Rotate curObject;
    public KanizsaGame kg;
    
    void OnTriggerStay2D(Collider2D collision)
    {
        if (curObject != null && collision.GetComponent<Rotate>() != curObject) return;
        if (collision.CompareTag("Pacman"))
        {
            if (correctPac == 10) return;
            curObject = collision.GetComponent<Rotate>();
            if (curObject != null)
            {
                if (curObject.curAngle == curObject.pacmanRotation[correctPac]) {
                    correct = true;
                    kg.CheckIfAll();
                }
                else {
                    curObject = null;
                    correct = false;
                }
            }
        }
        else if (collision.CompareTag("Line"))
        {
            if (correctLine == 10) return;
            curObject = collision.GetComponent<Rotate>();
            if (curObject != null)
            {
                if (curObject.curAngle == curObject.rotationAngles[correctLine]) {
                    correct = true;
                    kg.CheckIfAll();
                }
                else {
                    curObject = null;
                    correct = false;
                }
            }
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Pacman") || collision.CompareTag("Line"))
        {
            Rotate ob = collision.GetComponent<Rotate>();
            if (ob != null && ob != curObject ) return;
            else
            {
                curObject = null;
                correct = false;
            }

        }
    }
}
