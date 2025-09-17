namespace Monopoly
{
  public class Property
  {
    public string Name { get; set; }
    public int HouseCount { get; set; }

    public int CalculateRent()
    {
      if (Name == "Boardwalk")
      {
        return HouseCount switch
        {
          0 => 50,
          1 => 200,
          2 => 600,
          3 => 1400,
          4 => 1700,
          _ => 2000 // Hotel or invalid value
        };
      }

      return 0; // Default if property unknown
    }
  }
}