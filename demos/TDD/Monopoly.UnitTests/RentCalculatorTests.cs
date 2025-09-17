
namespace Monopoly.UnitTests;

[TestClass]
public class RentCalculatorTests
{
  [TestMethod]
  public void Rent_For_Single_Property_Is_Base_Rent()
  {
    // Arrange (Given)

    var calc = new RentCalculator();

    // Act (When)

    int rent = calc.GetRent(10);

    // Assert (Then)

    Assert.AreEqual(10, rent);
  }

  // write another test for rent doubles when players owns all properties in color group
  [TestMethod]
  public void Rent_Doubles_When_Player_Owns_All_Properties()
  {
    // Arrange (Given)
    var calc = new RentCalculator();

    // Act (When)
    int rent = calc.GetRent(10, ownsAll: true);

    // Assert (Then)
    Assert.AreEqual(20, rent);
  }
}