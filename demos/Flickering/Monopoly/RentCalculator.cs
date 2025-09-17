using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Monopoly
{
  public interface IProperty
  {
    string Name { get; }
    int CalculateRent(int houses, bool hotel, bool isMortgaged, bool ownsFullSet);
  }

  public abstract class BaseProperty : IProperty
  {
    public string Name { get; }
    protected int BaseRent { get; }
    protected int[] HouseRents { get; }
    protected int HotelRent { get; }

    protected BaseProperty(string name, int baseRent, int[] houseRents, int hotelRent)
    {
      Name = name;
      BaseRent = baseRent;
      HouseRents = houseRents;
      HotelRent = hotelRent;
    }

    public int CalculateRent(int houses, bool hotel, bool isMortgaged, bool ownsFullSet)
    {
      if (isMortgaged) return 0;
      if (hotel) return HotelRent;
      if (houses > 0 && houses <= HouseRents.Length) return HouseRents[houses - 1];
      int rent = BaseRent;
      if (ownsFullSet) rent *= 2;
      return rent;
    }
  }

  public class Boardwalk : BaseProperty
  {
    public Boardwalk()
      : base("Boardwalk", 50,
        new[] { 200, 600, 1100, 1700 }, 2000)
    { }
  }

  public class ParkPlace : BaseProperty
  {
    public ParkPlace()
      : base("Park Place", 35,
        new[] { 175, 500, 1100, 1300 }, 1500)
    { }
  }

  public class BalticAvenue : BaseProperty
  {
    public BalticAvenue()
      : base("Baltic Avenue", 4,
        new[] { 20, 60, 180, 320 }, 450)
    { }
  }

  public class RentCalculator
  {
    private readonly Dictionary<string, IProperty> _properties;
    private readonly Random _random = new Random();

    public RentCalculator(IEnumerable<IProperty> properties)
    {
      _properties = new Dictionary<string, IProperty>(StringComparer.OrdinalIgnoreCase);
      foreach (var property in properties)
      {
        _properties[property.Name] = property;
      }
    }

    public int CalculateRent(string propertyName, int houses, bool hotel, bool isMortgaged, bool ownsFullSet)
    {
      if (!_properties.TryGetValue(propertyName, out var property))
        throw new ArgumentException($"Unknown property: {propertyName}");
      return property.CalculateRent(houses, hotel, isMortgaged, ownsFullSet);
    }
    public async Task<int> CalculateRentAsync(
        string propertyName, int houses, bool hotel, bool isMortgaged, bool ownsFullSet)
    {
      await Task.Delay(10); // small consistent delay

      // Simulate 1-in-20 chance of "stalling"
      if (_random.Next(20) == 0)
        await Task.Delay(500); // force timeout in the test

      return CalculateRent(propertyName, houses, hotel, isMortgaged, ownsFullSet);
    }
  }
}
