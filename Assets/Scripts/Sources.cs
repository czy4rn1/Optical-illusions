
public class Sources : MyButton
{

    public AllPhotos allPhotos;

    public override void ButtonFunction()
    {
        allPhotos.Open();
    }
}
