namespace Monopoly
{
  public class Die
  {
    private static readonly Random _random = new Random();
    public int FaceValue { get; private set; }

    public Die()
    {
      Roll();
    }

    public void Roll()
    {
      FaceValue = _random.Next(1, 7); // 1–6
    }
  }
}