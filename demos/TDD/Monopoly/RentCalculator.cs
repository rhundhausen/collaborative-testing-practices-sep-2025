namespace Monopoly
{
  public class RentCalculator
  {
    public int GetRent(int baseRent, bool ownsAll_BADFLAG = false)
    {

      // return int

      return ownsAll_BADFLAG ? baseRent * 2 : baseRent;
    }
  }
}