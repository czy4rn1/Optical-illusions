using UnityEngine;

public class TypeButton : MyButton
{
    public Bootstrap bootstrap;
    public int type;
    public override void ButtonFunction()
    {
        bootstrap.OpenQuestion(type);
    }
}
