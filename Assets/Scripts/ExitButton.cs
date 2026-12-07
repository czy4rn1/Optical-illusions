using UnityEngine;

public class ExitButton : MyButton
{
    override public void ButtonFunction()
    {
        Application.Quit();
    }
}
