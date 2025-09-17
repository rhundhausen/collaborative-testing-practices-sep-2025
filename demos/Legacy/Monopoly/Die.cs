namespace Monopoly
{
  public class Die
  {
    private int _faceValue;
    public int FaceValue => _faceValue;

    private static readonly Random _random = new Random();

    public void Roll()
    {
      _faceValue = _random.Next(1, 7); // inclusive 1, exclusive 7 → values 1–6
    }
  }
}