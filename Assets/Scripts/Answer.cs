
public class Answer : MyButton
{
    public bool correct = false;
    public Question question;
    public TestQuestion q;
    public override void ButtonFunction()
    {
        if (q == null) question.ChooseAnswer(correct);
        else q.ChooseAnswer(correct);
    }
}
